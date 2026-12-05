# 亡灵杀手 64 位原生重建工程（Undead Slayer ARM64）

将经典动作手游《亡灵杀手》（原包 `com.nhncorp.skundeadgr` v3.1.7，Unity 3.5.6f4 32 位 Mono）完整迁移重构为 **Unity 2022.3 LTS 原生 64 位（`arm64-v8a` / IL2CPP）** 离线可开发工程，剥离加壳、计费与广告 SDK，并已修复贴图通道与场景脚本兼容性。

> **开箱即用**：本仓库包含完整 Unity 工程（脚本、场景、预制体、已修复贴图、音频、网格、动画、材质、Shader、工程配置与构建脚本），**不含** `.apk` / `.so` / `.dll` 等编译产物及 `Library/` 本地缓存。`git clone` 后即可直接用 Unity 2022.3 打开开发或一键出包。

---

## 原版 vs 64 位重建版对比

| 项目 | 原版 APK | 本工程 64 位重建版 |
| :--- | :--- | :--- |
| 包名 / 应用名 | `com.nhncorp.skundeadgr` / 亡灵杀手 | `com.nhncorp.skundeadgr.arm64` / 亡灵杀手64 |
| 引擎与后端 | Unity 3.5.6f4（Mono） | Unity 2022.3.62f3（IL2CPP） |
| CPU 架构 | 仅 `armeabi-v7a`（32 位） | 仅 `arm64-v8a`（原生 64 位） |
| Android SDK | `minSdk 7` / `targetSdk 17` | `minSdk 24` / `targetSdk 34`（已实测 Android 16 / API 36） |
| 壳 / 广告 / 计费 | 腾讯乐固 + 移动咪咕计费 + 广告 SDK | 已剥离，纯本地 C# 离线桩 |
| 画面与场景 | 20 场景 / 旧版粒子系统 | 20 场景完整迁移 / Shuriken 粒子桥接 / 523 张 ARGB4444 贴图通道已修复 |

---

## 仓库目录结构

```text
undead-slayer-arm64/
├── Assets/
│   ├── Editor/BuildAndroid64.cs             # 无头 Android arm64-v8a IL2CPP 构建脚本
│   ├── Plugins/Assembly-CSharp-firstpass/   # 离线计费桩 (CmBillingAndroid.cs)
│   ├── Scripts/Assembly-CSharp/             # 可读性重构后的游戏 C# 脚本 (240 个，含中文注释与语义化命名)
│   │   ├── SaveKeys.cs                      # 45 个 n03~n47 存档键语义常量表
│   │   ├── LegacyParticleEmitter.cs         # Unity 3.5 -> Shuriken 粒子运行时桥接
│   │   ├── Scenario.cs / ScenarioData.cs    # 已修复大小写冲突的大地图剧情组件
│   │   └── ...
│   ├── Scene/                               # 全部 20 个游戏场景 (Ready ~ Ending)
│   ├── GameObject/                          # 152 个预制体
│   ├── Resources/                           # 剧情立绘、技能图标、音效、弹窗预制体
│   ├── Texture2D/                           # 已修复通道的全部游戏贴图 (596 张)
│   ├── AudioClip/                           # 游戏音效与 BGM (58 段)
│   ├── AnimationClip/                       # 动画剪辑 (421 段)
│   ├── Mesh/ Material/ Font/ Shader/        # 3D 网格、材质、字体与升级后 Shader
│   └── link.xml                             # IL2CPP 防裁剪配置
├── Packages/                                # Unity 包清单
├── ProjectSettings/                         # Unity 2022.3 项目与构建配置
├── tools/
│   ├── build_android64.sh                   # 一键自检 + 无头编译 + ADB 安装启动脚本
│   ├── audit_scripts.py                     # 193 个场景/预制体脚本 GUID 与完整性自检
│   ├── migrate_project.py                   # 归档：Unity 3.5 -> 2022.3 自动化迁移脚本
│   └── fix_argb4444_pngs.py                 # 归档：AssetRipper ARGB4444 贴图通道修复脚本
├── docs/
│   ├── CODE_ARCHITECTURE.md                 # 全工程 244 个脚本模块架构与索引
│   ├── SAVE_KEYS.md                         # n03~n47 存档键名完整对照表
│   └── PORTING_NOTES.md                     # 详细移植改造与排错记录
├── .argb4444_fixed                          # 贴图修复完成防重入标记（勿删）
└── .gitignore                               # 屏蔽 Builds/*.apk、.so/.dll、Library 缓存
```

---

## 环境要求

- **Unity Editor**：`2022.3.62f3` LTS（推荐 Apple Silicon `arm64`）
  - 必装模块：Android Build Support（OpenJDK 11 + Android NDK r23b + Android SDK Build Tools 34）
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

### 3. 一键无头构建原生 64 位 APK
```bash
./tools/build_android64.sh
```
首次在新机器上会由 Unity 自动生成本地 `Library/` 缓存，构建产物输出至 `Builds/UndeadSlayer-arm64.apk`，构建日志在 `Logs/build-android64.log`。

### 4. 构建并安装到模拟器或真机
```bash
./tools/build_android64.sh --install --launch --serial emulator-5554
```

### 5. 在 Unity Editor 中打开二次开发
直接使用 **Unity `2022.3.62f3`** 打开仓库根目录即可编辑全部 20 个场景、脚本、材质、动画与数值。

> **注意**：仓库内的贴图已全部完成 ARGB4444 通道修复并带有 `.argb4444_fixed` 标记，**切勿删除该标记后重复执行 `tools/fix_argb4444_pngs.py`**。详细迁移记录与已知项见 [docs/PORTING_NOTES.md](docs/PORTING_NOTES.md)。
