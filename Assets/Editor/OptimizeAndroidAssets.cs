#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

/// <summary>
/// 一次性/幂等 Android 资产优化工具（供 `-executeMethod OptimizeAndroidAssets.RunAll` 调用）：
/// 1. 为全工程 750+ 张非可读贴图配置 Android 硬件压缩（UI/立绘/3D角色与武器 ASTC 4x4，大尺寸场景与特效 ASTC 6x6，图标保持 RGBA32），
///    并为全部 3D 角色/武器/场景/光照贴图启用 Kaiser Mipmap + Trilinear 三线性过滤 + Aniso 8 各向异性采样（不动 UI/2D 贴图），
///    不修改任何 .png 像素文件（严格保留 .argb4444_fixed 修复成果）；
/// 2. 为 83 段音频配置 Android 导入参数（BGM 使用 Streaming+Vorbis，短音效使用 DecompressOnLoad+Vorbis+Mono）；
/// 3. 绑定高清应用图标（传统图标 + Android 自适应前景/背景图标）与纯黑启动底色。
/// </summary>
public static class OptimizeAndroidAssets
{
    private static readonly HashSet<string> Shaded3DShaderNames = new HashSet<string>(StringComparer.Ordinal)
    {
        "Mobile/VertexLit (Only Directional Lights)",
        "Mobile/Diffuse",
        "Mobile/VertexLit",
        "Mobile/Bumped Specular",
        "Mobile/Legacy/Lightmap/Lightmap Only"
    };

    private static readonly string[] UiPrefixes = new string[]
    {
        "pop_", "bg_", "bt_", "txt_", "icon_", "ico_", "img_", "ui_", "prt_",
        "face", "cc_", "portrait", "skill", "weapon", "armor", "acce", "gem",
        "treasure", "num", "logo", "ci_", "bi", "intro", "cutin", "title", "ingame_pack"
    };

    private static HashSet<string> Collect3DShadedTexturePaths()
    {
        HashSet<string> result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string[] matGuids = AssetDatabase.FindAssets("t:Material", new string[] { "Assets/Material" });
        for (int i = 0; i < matGuids.Length; i++)
        {
            string matPath = AssetDatabase.GUIDToAssetPath(matGuids[i]);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null || mat.shader == null || !Shaded3DShaderNames.Contains(mat.shader.name))
            {
                continue;
            }
            string[] deps = AssetDatabase.GetDependencies(matPath, false);
            for (int d = 0; d < deps.Length; d++)
            {
                if (deps[d].EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                    && !deps[d].StartsWith("Assets/Resources/", StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(deps[d]);
                }
            }
        }
        return result;
    }

    private static bool IsHighQualityUiTexture(string assetPath, string fileNameLower)
    {
        if (assetPath.StartsWith("Assets/Resources/", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        for (int i = 0; i < UiPrefixes.Length; i++)
        {
            if (fileNameLower.StartsWith(UiPrefixes[i], StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }

    public static void RunAll()
    {
        int texUpdated = OptimizeTextures();
        int audioUpdated = OptimizeAudio();
        ApplyAppIconsAndSplash();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[OptimizeAndroidAssets] Completed: textures=" + texUpdated + ", audio=" + audioUpdated);
    }

    private static int OptimizeTextures()
    {
        HashSet<string> shaded3DTextures = Collect3DShadedTexturePaths();
        Debug.Log("[OptimizeAndroidAssets] Detected 3D shaded textures for Mipmap+Trilinear+Aniso8: " + shaded3DTextures.Count);

        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new string[] { "Assets/Texture2D", "Assets/Resources" });
        int updated = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(path) || !path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                TextureImporterPlatformSettings androidSettings = importer.GetPlatformTextureSettings("Android");
                bool isAppIcon = fileName.StartsWith("app_icon_", StringComparison.Ordinal);
                bool is3DShaded = !isAppIcon && shaded3DTextures.Contains(path);

                importer.GetSourceTextureWidthAndHeight(out int srcW, out int srcH);
                bool isSmall3DModelTex = is3DShaded && Mathf.Max(srcW, srcH) <= 256;

                TextureImporterFormat targetFormat;
                if (isAppIcon)
                {
                    targetFormat = TextureImporterFormat.RGBA32;
                }
                else if (importer.textureType == TextureImporterType.NormalMap
                    || isSmall3DModelTex
                    || IsHighQualityUiTexture(path, fileName))
                {
                    targetFormat = TextureImporterFormat.ASTC_4x4;
                }
                else
                {
                    targetFormat = TextureImporterFormat.ASTC_6x6;
                }

                int targetMaxSize = isAppIcon ? 512 : Mathf.Clamp(importer.maxTextureSize, 64, 2048);
                bool needUpdate = !androidSettings.overridden
                    || androidSettings.format != targetFormat
                    || androidSettings.maxTextureSize != targetMaxSize
                    || androidSettings.compressionQuality != 50;

                if (is3DShaded)
                {
                    if (!importer.mipmapEnabled
                        || importer.mipmapFilter != TextureImporterMipFilter.KaiserFilter
                        || importer.filterMode != FilterMode.Trilinear
                        || importer.anisoLevel != 8)
                    {
                        importer.mipmapEnabled = true;
                        importer.mipmapFilter = TextureImporterMipFilter.KaiserFilter;
                        importer.filterMode = FilterMode.Trilinear;
                        importer.anisoLevel = 8;
                        needUpdate = true;
                    }
                }
                else if ((isAppIcon || path.StartsWith("Assets/Resources/Gamepad/", StringComparison.OrdinalIgnoreCase))
                    && (importer.mipmapEnabled || importer.wrapMode != TextureWrapMode.Clamp))
                {
                    importer.mipmapEnabled = false;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    needUpdate = true;
                }

                if (!needUpdate)
                {
                    continue;
                }

                androidSettings.name = "Android";
                androidSettings.overridden = true;
                androidSettings.maxTextureSize = targetMaxSize;
                androidSettings.format = targetFormat;
                androidSettings.compressionQuality = 50;
                androidSettings.resizeAlgorithm = TextureResizeAlgorithm.Mitchell;
                importer.SetPlatformTextureSettings(androidSettings);
                importer.SaveAndReimport();
                updated++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        return updated;
    }

    private static int OptimizeAudio()
    {
        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new string[] { "Assets/AudioClip", "Assets/Resources" });
        int updated = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(path))
                {
                    continue;
                }
                AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
                if (importer == null)
                {
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                bool isBgm = fileName.StartsWith("bgm_", StringComparison.Ordinal);

                AudioClipLoadType targetLoad = isBgm ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                bool targetMono = !isBgm;
                float targetQuality = isBgm ? 0.65f : 0.7f;

                AudioImporterSampleSettings cur = importer.GetOverrideSampleSettings("Android");
                bool hasOverride = importer.ContainsSampleSettingsOverride("Android");
                bool needUpdate = !hasOverride
                    || importer.forceToMono != targetMono
                    || cur.loadType != targetLoad
                    || cur.compressionFormat != AudioCompressionFormat.Vorbis
                    || Mathf.Abs(cur.quality - targetQuality) > 0.01f;

                if (!needUpdate)
                {
                    continue;
                }

                importer.forceToMono = targetMono;
                AudioImporterSampleSettings settings = new AudioImporterSampleSettings
                {
                    loadType = targetLoad,
                    compressionFormat = AudioCompressionFormat.Vorbis,
                    quality = targetQuality,
                    sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate,
                    preloadAudioData = !isBgm
                };
                importer.SetOverrideSampleSettings("Android", settings);
                importer.SaveAndReimport();
                updated++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        return updated;
    }

    public static void ApplyAppIconsAndSplash()
    {
        Texture2D icon512 = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/app_icon_512.png");
        Texture2D iconBg = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/app_icon_bg.png");
        Texture2D iconFg = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/app_icon_fg.png");

        if (icon512 != null)
        {
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new Texture2D[] { icon512 }, IconKind.Any);
        }

        if (iconBg != null && iconFg != null)
        {
            PlatformIcon[] adaptiveIcons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
            for (int i = 0; i < adaptiveIcons.Length; i++)
            {
                adaptiveIcons[i].SetTextures(iconBg, iconFg);
            }
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, adaptiveIcons);
        }

        PlayerSettings.SplashScreen.backgroundColor = Color.black;
        PlayerSettings.SplashScreen.overlayOpacity = 0f;
        Debug.Log("[OptimizeAndroidAssets] Applied HD default + Android Adaptive icons & pure-black splash background.");
    }
}
#endif
