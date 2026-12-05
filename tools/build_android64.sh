#!/usr/bin/env bash
set -euo pipefail

# One-command headless Android arm64-v8a IL2CPP build (+ optional ADB install/launch)
# Usage:
#   ./tools/build_android64.sh
#   ./tools/build_android64.sh --install
#   ./tools/build_android64.sh --install --launch --serial emulator-5554

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
UNITY_BIN="${UNITY_BIN:-/Applications/Unity/Hub/Editor/6000.6.12f1/Unity.app/Contents/MacOS/Unity}"
APK_PATH="$PROJECT_ROOT/Builds/UndeadSlayer-arm64.apk"
LOG_PATH="$PROJECT_ROOT/Logs/build-android64.log"
PKG_NAME="com.nhncorp.skundeadgr.arm64"
ACTIVITY="com.unity3d.player.UnityPlayerActivity"

DO_INSTALL=0
DO_LAUNCH=0
ADB_SERIAL=""

while [[ $# -gt 0 ]]; do
  case "$1" in
    --install) DO_INSTALL=1; shift ;;
    --launch)  DO_LAUNCH=1; shift ;;
    --serial)  ADB_SERIAL="${2:-}"; shift 2 ;;
    -h|--help)
      sed -n '3,9p' "$0"
      exit 0
      ;;
    *)
      echo "Unknown option: $1" >&2
      exit 2
      ;;
  esac
done

if [[ ! -x "$UNITY_BIN" ]]; then
  echo "Unity Editor not found at: $UNITY_BIN" >&2
  echo "Set UNITY_BIN=/path/to/Unity and retry." >&2
  exit 1
fi

echo "==> Running pre-flight script & asset audit..."
python3 "$SCRIPT_DIR/audit_scripts.py"

mkdir -p "$PROJECT_ROOT/Logs" "$PROJECT_ROOT/Builds"
echo "==> Building arm64-v8a IL2CPP APK with Unity 6 (6000.6.12f1)..."
"$UNITY_BIN" \
  -batchmode -nographics -quit \
  -projectPath "$PROJECT_ROOT" \
  -buildTarget Android \
  -executeMethod BuildAndroid64.PerformBuild \
  -logFile "$LOG_PATH"

echo "==> Build succeeded: $APK_PATH"
ls -lh "$APK_PATH"
echo "==> Verifying native ABIs in APK:"
unzip -l "$APK_PATH" | grep "lib/"

if [[ "$DO_INSTALL" -eq 1 || "$DO_LAUNCH" -eq 1 ]]; then
  ADB_ARGS=()
  if [[ -n "$ADB_SERIAL" ]]; then
    ADB_ARGS=(-s "$ADB_SERIAL")
  fi
  if [[ "$DO_INSTALL" -eq 1 ]]; then
    echo "==> Installing APK via adb ${ADB_ARGS[*]:-(default device)}..."
    adb "${ADB_ARGS[@]}" install -r "$APK_PATH"
  fi
  if [[ "$DO_LAUNCH" -eq 1 ]]; then
    echo "==> Launching $PKG_NAME/$ACTIVITY..."
    adb "${ADB_ARGS[@]}" shell am force-stop "$PKG_NAME"
    adb "${ADB_ARGS[@]}" shell am start -n "$PKG_NAME/$ACTIVITY"
  fi
fi
