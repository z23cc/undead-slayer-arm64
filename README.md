# 亡灵杀手 64 位原生重建工程（Undead Slayer ARM64）

将经典动作手游《亡灵杀手》（原包 `com.nhncorp.skundeadgr` v3.1.7，Unity 3.5.6f4 32 位 Mono）完整迁移重构并升级至 **Unity 6（`6000.6.12f1`）原生 64 位（`arm64-v8a` / IL2CPP + Android 16KB 页对齐）** 离线可开发工程，剥离加壳、计费与广告 SDK，修复 523 张 ARGB4444 贴图通道、升级全量中英双语 TextCore 矢量字体，并完成全部 244 个脚本的可读性重构与中文注释。

> **开箱即用**：本仓库包含完整 Unity 6 工程（脚本、场景、预制体、已修复贴图、Noto Sans SC 开源字体、音频、网格、动画、材质、Shader、工程配置与构建脚本），**不含** `.apk` / `.so` / `.dll` 等编译产物及 `Library/` 本地缓存。`git clone` 后即可直接用 **Unity `6000.6.12f1`** 打开开发或一键出包。
> 如需回退到 Unity 2022.3 LTS 版本，仓库已保留稳定基线标签 `v2022.3-stable`。

---

## 原版 vs Unity 6 64 位重建版对比

| 项目 | 原版 APK | 本工程 Unity 6 重建版 |
| :--- | :--- | :--- |
| 包名 / 应用名 | `com.nhncorp.skundeadgr` / 亡灵杀手 | `com.nhncorp.skundeadgr.arm64` / 亡灵杀手64 |
| 引擎与后端 | Unity 3.5.6f4（Mono） | **Unity 6 (`6000.6.12f1`)** / IL2CPP / NDK r27c |
| CPU 架构与页对齐 | 仅 `armeabi-v7a`（32 位） | 仅 `arm64-v8a`（**原生 16KB / `0x4000` 页对齐**） |
| Android SDK | `minSdk 7` / `targetSdk 17` | `minSdk 26` / `targetSdk 36`（已实测 Android 16 / API 36） |
| 壳 / 广告 / 计费 | 腾讯乐固 + 移动咪咕计费 + 广告 SDK | 已剥离，纯本地 C# 离线桩 |
| 渲染、字体与场景 | 20 场景 / 旧粒子 / 静态位图字体 / 3:2 拉伸 | 20 场景（0 `GUILayer`）/ Shuriken 粒子桥接 / **4× MSAA + ASTC 硬件压缩（显存 -71%）** / **Noto Sans SC 子集化字体（1.91 MB）** / **全面屏与 SafeArea 无拉伸适配** / **7 模块精简引擎裁剪（APK 39.8 MB）** |

---

## 仓库目录结构

```text
undead-slayer-arm64/
├── Assets/
│   ├── Editor/
│   │   ├── BuildAndroid64.cs                # Unity 6 无头 Android arm64-v8a IL2CPP 构建脚本
│   │   └── OptimizeAndroidAssets.cs         # Android ASTC 贴图/Vorbis 音频/高清自适应图标一键配置脚本
│   ├── Plugins/Assembly-CSharp-firstpass/   # 离线计费桩 (CmBillingAndroid.cs)
│   ├── Scripts/Assembly-CSharp/             # 100% 可读性重构与中文注释的 C# 脚本 (242 个)
│   │   ├── SaveKeys.cs                      # 45 个 n03~n47 存档键语义常量表
│   │   ├── SaveBackup.cs                    # 跨设备 JSON 存档备份/恢复（剪贴板 + 本地文件）
│   │   ├── ScreenAdapter.cs                 # 全面屏 3:2 安全区 UI 适配与 3D 宽屏渲染工具
│   │   ├── LegacyParticleEmitter.cs         # Unity 3.5 -> Shuriken 粒子运行时桥接
│   │   ├── Scenario.cs / ScenarioData.cs    # 已修复大小写冲突的大地图剧情组件
│   │   └── ...
│   ├── Scene/                               # 全部 20 个游戏场景 (Ready ~ Ending)
│   ├── GameObject/                          # 152 个预制体
│   ├── Font/                                # Noto Sans SC 开源字体 (KE_12.otf / KE_bold_14.otf, SIL OFL) + imagenum3
│   ├── Resources/                           # 剧情立绘、技能图标、音效、弹窗预制体
│   ├── Texture2D/                           # 已修复通道的全部游戏贴图 (596 张)
│   ├── AudioClip/                           # 游戏音效与 BGM (58 段)
│   ├── AnimationClip/                       # 动画剪辑 (421 段)
│   ├── Mesh/ Material/ Shader/              # 3D 网格、材质与升级后 Shader
│   └── link.xml                             # IL2CPP 防裁剪配置
├── Packages/                                # Unity 6.6 精简包清单
├── ProjectSettings/                         # Unity 6.6 项目与构建配置
├── tools/
│   ├── build_android64.sh                   # 一键自检 + Unity 6.6 无头编译 + ADB 安装启动脚本
│   ├── audit_scripts.py                     # 193 个场景/预制体脚本 GUID、旧粒子与 GUILayer 自检
│   ├── subset_fonts.py                      # 基于 hb-subset 的 Noto Sans SC 字体子集化瘦身脚本
│   ├── migrate_project.py                   # 归档：Unity 3.5 -> 2022.3 自动化迁移脚本
│   └── fix_argb4444_pngs.py                 # 归档：AssetRipper ARGB4444 贴图通道修复脚本
├── docs/
│   ├── CODE_ARCHITECTURE.md                 # 全工程 244 个脚本模块架构与索引（100% 覆盖）
│   ├── SAVE_KEYS.md                         # n03~n47 存档键名完整对照表
│   └── PORTING_NOTES.md                     # 详细移植改造与 Unity 6 升级排错记录
├── .argb4444_fixed                          # 贴图修复完成防重入标记（勿删）
└── .gitignore                               # 屏蔽 Builds/*.apk、.so/.dll、Library 缓存
```

---

## 环境要求

- **Unity Editor**：`6000.6.12f1`（Unity 6.6，推荐 Apple Silicon `arm64`）
  - 必装模块：Android Build Support（OpenJDK 17 + Android NDK r27c + Android SDK Build Tools 36 + Platforms 34/36/37）
- **Python 3**（用于构建前自检）
- **ADB**（`android-platform-tools`）

---

## 快速开始（Clone 即开发/构建）

### 1. 克隆仓库
```bash
git clone git@github.com:z23cc/undead-slayer-arm64.git
cd undead-slayer-arm64
```

### 2. 构建前完整性自检
```bash
python3 tools/audit_scripts.py
```

### 3. 一键无头构建原生 64 位（16KB 对齐）APK
```bash
./tools/build_android64.sh
```
首次在新机器上会由 Unity 6 自动生成本地 `Library/` 缓存，构建产物输出至 `Builds/UndeadSlayer-arm64.apk`，构建日志在 `Logs/build-android64.log`。

### 4. 构建并安装到模拟器或真机
```bash
./tools/build_android64.sh --install --launch --serial emulator-5554
```

### 5. 在 Unity Editor 中打开二次开发
直接使用 **Unity `6000.6.12f1`** 打开仓库根目录即可编辑全部 20 个场景、脚本、材质、动画与数值。

> **注意**：仓库内的贴图已全部完成 ARGB4444 通道修复并带有 `.argb4444_fixed` 标记，**切勿删除该标记后重复执行 `tools/fix_argb4444_pngs.py`**。详细迁移与 Unity 6 升级记录见 [docs/PORTING_NOTES.md](docs/PORTING_NOTES.md)。
