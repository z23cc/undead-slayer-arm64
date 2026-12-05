# 亡灵杀手 64 位原生重建工程（Undead Slayer ARM64）

将经典动作手游《亡灵杀手》（原包 `com.nhncorp.skundeadgr` v3.1.7，Unity 3.5.6f4 32 位 Mono）清理加壳/广告/计费层，迁移重构为 **Unity 2022.3 LTS 原生 64 位（`arm64-v8a` / IL2CPP）** 的离线开发工程。

> **仓库说明**：本仓库**仅包含 Unity C# 代码、Shader、场景/预制体/材质 YAML、工程配置、构建脚本与移植文档**（约 5 MB，零二进制文件），不包含任何原版贴图、音频、网格、动画、字体或 APK 构建产物。

---

## 原版 vs 64 位重建版对比

| 项目 | 原版 APK | 本工程 64 位重建版 |
| :--- | :--- | :--- |
| 包名 / 应用名 | `com.nhncorp.skundeadgr` / 亡灵杀手 | `com.nhncorp.skundeadgr.arm64` / 亡灵杀手64 |
| 引擎与后端 | Unity 3.5.6f4（Mono） | Unity 2022.3.62f3（IL2CPP） |
| CPU 架构 | 仅 `armeabi-v7a`（32 位） | 仅 `arm64-v8a`（原生 64 位） |
| Android SDK | `minSdk 7` / `targetSdk 17` | `minSdk 24` / `targetSdk 34`（已实测 Android 16 / API 36） |
| 壳 / 广告 / 计费 | 腾讯乐固 + 移动咪咕计费 + 广告 SDK | 已剥离，纯本地 C# 离线桩 |
| 画面与场景 | 20 场景 / 旧版粒子系统 | 20 场景完整迁移 / Shuriken 粒子桥接 / 修复 523 张 ARGB4444 贴图通道 |

---

## 仓库目录结构

```text
undead-slayer-arm64/
├── Assets/
│   ├── Editor/BuildAndroid64.cs             # 无头 Android arm64-v8a IL2CPP 构建脚本
│   ├── Plugins/Assembly-CSharp-firstpass/   # 离线计费桩 (CmBillingAndroid.cs)
│   ├── Scripts/Assembly-CSharp/             # 迁移后的游戏 C# 脚本 (239 个)
│   │   ├── LegacyParticleEmitter.cs         # Unity 3.5 -> Shuriken 粒子运行时桥接
│   │   ├── Scenario.cs / ScenarioData.cs    # 已修复大小写冲突的大地图剧情组件
│   │   └── ...
│   ├── Scene/                               # 全部 20 个游戏场景 YAML (Ready ~ Ending)
│   ├── GameObject/                          # 152 个预制体 YAML
│   ├── Material/                            # 318 个材质 YAML
│   ├── MonoBehaviour/                       # GUISkin 配置
│   ├── Resources/                           # 弹窗预制体与轻量文本配置（不含媒体二进制）
│   ├── Shader/                              # 11 个 Shader（含升级后的 Mobile-BumpSpec.shader）
│   └── link.xml                             # IL2CPP 防裁剪配置
├── Packages/                                # Unity 包清单
├── ProjectSettings/                         # Unity 2022.3 项目与构建配置
├── tools/
│   ├── build_android64.sh                   # 一键自检 + 无头编译 + ADB 安装启动脚本
│   ├── audit_scripts.py                     # 193 个场景/预制体脚本 GUID 与完整性自检
│   ├── migrate_project.py                   # Unity 3.5 -> 2022.3 自动化迁移脚本（归档参考）
│   └── fix_argb4444_pngs.py                 # AssetRipper 2.0.0 ARGB4444 贴图通道修复脚本
├── docs/
│   └── PORTING_NOTES.md                     # 详细移植改造与排错记录
└── .gitignore                               # 屏蔽全部二进制媒体、重资产与 Unity 缓存
```

---

## 环境要求

- **Unity Editor**：`2022.3.62f3` LTS（推荐 Apple Silicon `arm64`）
  - 必装模块：Android Build Support（OpenJDK 11 + Android NDK r23b + Android SDK Build Tools 34）
- **Python 3**（修复贴图通道时需 `Pillow`）
- **ADB**（`android-platform-tools`）

---

## 本地开发与编译流程

### 1. 准备本地游戏资产（仅首次在全新机器 clone 时需要）
由于本仓库不含二进制媒体与原始重资产，若在全新环境编译完整 APK，请先使用 `AssetRipper 2.0.0` 从您自有的原版 APK 导出以下目录并放回本地对应路径（均已被 `.gitignore` 忽略，不会污染 Git）：
- `Assets/Texture2D/`、`Assets/AudioClip/`、`Assets/Mesh/`、`Assets/AnimationClip/`、`Assets/Font/`
- `Assets/Resources/` 中的 `.png` 与 `.mp3` 文件及其 `.meta`

然后执行一次 ARGB4444 贴图通道修复（脚本自带 `.argb4444_fixed` 防重入保护）：
```bash
python3 tools/fix_argb4444_pngs.py
```

### 2. 构建前代码与场景引用自检
```bash
python3 tools/audit_scripts.py
```

### 3. 一键无头构建 64 位 APK
```bash
./tools/build_android64.sh
```
构建产物输出至 `Builds/UndeadSlayer-arm64.apk`，构建日志在 `Logs/build-android64.log`。

### 4. 构建并安装到模拟器或真机
```bash
./tools/build_android64.sh --install --launch --serial emulator-5554
```

### 5. 在 Unity Editor 中继续开发
使用 **Unity `2022.3.62f3`** 打开本目录即可直接修改 C# 脚本、Shader、场景与数值。详细迁移细节与已知说明见 [docs/PORTING_NOTES.md](docs/PORTING_NOTES.md)。
