#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Android 原生 64 位（arm64-v8a / IL2CPP）无头构建脚本（兼容 Unity 6+），供命令行 `-executeMethod BuildAndroid64.PerformBuild` 调用。
/// </summary>
public static class BuildAndroid64
{
    /// <summary>配置 Android 64 位构建参数并输出 Builds/UndeadSlayer-arm64.apk。</summary>
    public static void PerformBuild()
    {
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string buildsDir = Path.Combine(projectRoot, "Builds");
        Directory.CreateDirectory(buildsDir);
        string apkPath = Path.Combine(buildsDir, "UndeadSlayer-arm64.apk");

        PlayerSettings.companyName = "hidea";
        PlayerSettings.productName = "亡灵杀手64";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.nhncorp.skundeadgr.arm64");
        PlayerSettings.bundleVersion = "3.1.7-arm64";
        PlayerSettings.Android.bundleVersionCode = 20261206;

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Unity_4_8);
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Minimal);
        PlayerSettings.stripEngineCode = true;

        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        // 关闭 Swappy（optimizedFramePacing），避免在部分模拟器/GLES 驱动上等待 presentation timestamps 导致首帧死锁
        PlayerSettings.Android.optimizedFramePacing = false;

        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new GraphicsDeviceType[] { GraphicsDeviceType.OpenGLES3 });

        // Force Android build target if needed
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }

        // 应用高清应用图标、自适应前景/背景图标与纯黑启动背景
        OptimizeAndroidAssets.ApplyAppIconsAndSplash();

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && File.Exists(Path.Combine(projectRoot, s.path)))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[BuildAndroid64] No enabled scenes found in EditorBuildSettings!");
            EditorApplication.Exit(1);
            return;
        }

        // 清理增量构建遗留的 Gradle assets/bin/Data 分片目录，防止资产瘦身（如字体子集化）后残留旧 .split* 文件导致包体膨胀或 AsyncRead 死循环
        string gradleAssetsDataDir = Path.Combine(projectRoot, "Library", "Bee", "Android", "Prj", "IL2CPP", "Gradle", "unityLibrary", "src", "main", "assets", "bin", "Data");
        if (Directory.Exists(gradleAssetsDataDir))
        {
            Debug.Log("[BuildAndroid64] Cleaning stale Gradle staged assets: " + gradleAssetsDataDir);
            Directory.Delete(gradleAssetsDataDir, true);
        }

        Debug.Log("[BuildAndroid64] Building " + scenes.Length + " scenes (Unity " + Application.unityVersion + ") to " + apkPath);
        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        BuildSummary summary = report.summary;
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("[BuildAndroid64] SUCCESS: " + apkPath + " (" + summary.totalSize + " bytes)");
        }
        else
        {
            Debug.LogError("[BuildAndroid64] FAILED: " + summary.result + " errors=" + summary.totalErrors);
            EditorApplication.Exit(1);
        }
    }
}
#endif
