using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 现代双指虚拟手柄与实体手柄控制器（默认开启）：
/// 1. 左半屏浮动 360° 虚拟摇杆（带智能跟随防死区与闲置柔和提示环），彻底替代单指点地拖屏；
/// 2. 右下角 3 键动作组（闪避 / EX 蓄力 / 擒拿，马战自动切为「跳跃」），按实时 SP 与状态动态高亮（含 EX QTE 金色脉冲提示）；
/// 3. 战斗中启用多点触控并独立追踪 fingerId，左手推摇杆的同时右手可无缝点击技能栏、宠物、副将切换与暂停图标；
/// 4. 顺带支持蓝牙/USB 实体手柄与键盘测试输入，并在设置/暂停菜单支持一键切换「虚拟手柄 / 原版触屏」。
/// </summary>
public static class VirtualGamepad
{
	private const string PrefKey = "virtual_gamepad_enabled";

	private static bool initialized;

	private static bool gamepadModeEnabled = true;

	private static VirtualGamepadRunner runner;

	private static Font cachedUiFont;

	// 当前活跃战斗/骑乘控制器引用（零 FindObjectOfType 轮询）
	private static Cha_Control activeHero;

	private static Cha_Control_ride_horse activeHorse;

	// 当前帧输出状态（供 Cha_Control / Cha_Control_ride_horse 消费）
	private static Vector2 moveVector;

	private static bool dodgePending;

	private static bool grabPending;

	private static bool jumpPending;

	private static bool exQteTapPending;

	private static bool chargeHeld;

	private static bool prevChargeHeld;

	private static bool chargeJustReleased;

	public static bool GamepadModeEnabled
	{
		get
		{
			EnsureInitialized();
			return gamepadModeEnabled;
		}
		set
		{
			EnsureInitialized();
			if (gamepadModeEnabled == value)
			{
				SyncMultiTouch();
				return;
			}
			gamepadModeEnabled = value;
			PlayerPrefs.SetInt(PrefKey, gamepadModeEnabled ? 1 : 0);
			PlayerPrefs.Save();
			ResetInputs();
			SyncMultiTouch();
		}
	}

	public static bool IsActiveInGameplay
	{
		get
		{
			if (!GamepadModeEnabled || Time.timeScale <= 0.01f)
			{
				return false;
			}
			if (activeHero != null && activeHero.isActiveAndEnabled && activeHero.IsGamepadControllable)
			{
				return true;
			}
			if (activeHorse != null && activeHorse.isActiveAndEnabled && activeHorse.IsGamepadControllable)
			{
				return true;
			}
			return false;
		}
	}

	public static Vector2 MoveVector
	{
		get { return moveVector; }
	}

	public static bool ChargeHeld
	{
		get { return chargeHeld; }
	}

	public static bool ChargeJustReleased
	{
		get { return chargeJustReleased; }
	}

	public static void Toggle()
	{
		GamepadModeEnabled = !GamepadModeEnabled;
	}

	public static string GetToggleLabel(int language, bool compact = false)
	{
		if (language == 1)
		{
			if (compact)
			{
				return GamepadModeEnabled ? "手柄：开" : "手柄：关";
			}
			return GamepadModeEnabled ? "虚拟手柄：开" : "虚拟手柄：关";
		}
		if (compact)
		{
			return GamepadModeEnabled ? "Pad: ON" : "Pad: OFF";
		}
		return GamepadModeEnabled ? "Gamepad: ON" : "Gamepad: OFF";
	}

	public static void RegisterFont(Font font)
	{
		if (font != null)
		{
			cachedUiFont = font;
		}
	}

	public static void RegisterHero(Cha_Control hero)
	{
		activeHero = hero;
		EnsureRunner();
		ResetInputs();
		SyncMultiTouch();
	}

	public static void UnregisterHero(Cha_Control hero)
	{
		if (activeHero == hero)
		{
			activeHero = null;
			ResetInputs();
			SyncMultiTouch();
		}
	}

	public static void RegisterHorse(Cha_Control_ride_horse horse)
	{
		activeHorse = horse;
		EnsureRunner();
		ResetInputs();
		SyncMultiTouch();
	}

	public static void UnregisterHorse(Cha_Control_ride_horse horse)
	{
		if (activeHorse == horse)
		{
			activeHorse = null;
			ResetInputs();
			SyncMultiTouch();
		}
	}

	public static bool ConsumeDodge()
	{
		if (dodgePending)
		{
			dodgePending = false;
			return true;
		}
		return false;
	}

	public static bool ConsumeGrab()
	{
		if (grabPending)
		{
			grabPending = false;
			return true;
		}
		return false;
	}

	public static bool ConsumeJump()
	{
		if (jumpPending)
		{
			jumpPending = false;
			return true;
		}
		return false;
	}

	public static bool ConsumeExQteTap()
	{
		if (exQteTapPending)
		{
			exQteTapPending = false;
			return true;
		}
		return false;
	}

	public static void ResetInputs()
	{
		moveVector = Vector2.zero;
		dodgePending = false;
		grabPending = false;
		jumpPending = false;
		exQteTapPending = false;
		chargeHeld = false;
		prevChargeHeld = false;
		chargeJustReleased = false;
		if (runner != null)
		{
			runner.ClearTouchTracking();
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void AutoInitialize()
	{
		EnsureInitialized();
		EnsureRunner();
		SyncMultiTouch();
	}

	private static void EnsureInitialized()
	{
		if (initialized)
		{
			return;
		}
		initialized = true;
		gamepadModeEnabled = PlayerPrefs.GetInt(PrefKey, 1) != 0;
	}

	private static void EnsureRunner()
	{
		if (runner != null)
		{
			return;
		}
		GameObject go = new GameObject("__VirtualGamepad");
		Object.DontDestroyOnLoad(go);
		runner = go.AddComponent<VirtualGamepadRunner>();
	}

	private static void SyncMultiTouch()
	{
		bool wantMultiTouch = GamepadModeEnabled && (activeHero != null || activeHorse != null);
		Input.multiTouchEnabled = wantMultiTouch;
	}

	/// <summary>
	/// 跨场景常驻的虚拟手柄触控解析与 IMGUI 渲染器。
	/// 挂在 DefaultExecutionOrder(-50) 确保每帧先于 Cha_Control.Update 解析摇杆与按键输入。
	/// </summary>
	[DefaultExecutionOrder(-50)]
	private class VirtualGamepadRunner : MonoBehaviour
	{
		private int joyFingerId = -1;

		private Vector2 joyOrigin;

		private Vector2 joyKnobPos;

		private bool mouseJoyActive;

		private int dodgeFingerId = -1;

		private int chargeFingerId = -1;

		private int grabFingerId = -1;

		private int jumpFingerId = -1;

		// 按钮物理屏幕坐标（左下角原点，与 Input.touch.position 一致）
		private Vector2 dodgeCenter;

		private float dodgeRadius;

		private Vector2 chargeCenter;

		private float chargeRadius;

		private Vector2 grabCenter;

		private float grabRadius;

		private Vector2 jumpCenter;

		private float jumpRadius;

		private Vector2 idleJoyCenter;

		private float joyBaseRadius;

		private float joyKnobRadius;

		private float joyMaxTravel;

		// 缓存的国风青铜金纹勋章贴图（Resources/Gamepad）
		private Texture2D joyBaseTex;

		private Texture2D joyDirGlowTex;

		private Texture2D joyKnobTex;

		private Texture2D btnDodgeTex;

		private Texture2D btnChargeTex;

		private Texture2D btnGrabTex;

		private Texture2D btnJumpTex;

		private Texture2D btnPressedGlowTex;

		private bool assetsLoaded;

		private GUIStyle labelStyle;

		private GUIStyle subLabelStyle;

		private int cachedFontSize = -1;

		private bool wasActiveLastFrame;

		private void Awake()
		{
			SceneManager.sceneLoaded += OnSceneLoaded;
			EnsureTextures();
		}

		private void OnDestroy()
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			ResetInputs();
			SyncMultiTouch();
		}

		public void ClearTouchTracking()
		{
			joyFingerId = -1;
			mouseJoyActive = false;
			dodgeFingerId = -1;
			chargeFingerId = -1;
			grabFingerId = -1;
			jumpFingerId = -1;
		}

		private void Update()
		{
			bool active = IsActiveInGameplay;
			if (!active)
			{
				if (wasActiveLastFrame)
				{
					ResetInputs();
					wasActiveLastFrame = false;
				}
				return;
			}
			wasActiveLastFrame = true;

			if (!Input.multiTouchEnabled)
			{
				Input.multiTouchEnabled = true;
			}

			UpdateLayoutMetrics();

			bool isRideMode = (activeHorse != null && activeHorse.isActiveAndEnabled && activeHorse.IsGamepadControllable)
				&& (activeHero == null || !activeHero.isActiveAndEnabled || !activeHero.IsGamepadControllable);

			prevChargeHeld = chargeHeld;
			dodgePending = false;
			grabPending = false;
			jumpPending = false;
			exQteTapPending = false;

			Vector2 touchMove = Vector2.zero;
			bool touchChargeHeld = false;

			if (Input.touchCount > 0)
			{
				ProcessMultiTouch(isRideMode, out touchMove, out touchChargeHeld);
			}
			else
			{
				// 清除意外断触的 fingerId
				if (joyFingerId != -1 || dodgeFingerId != -1 || chargeFingerId != -1 || grabFingerId != -1 || jumpFingerId != -1)
				{
					ClearTouchTracking();
				}
				// 编辑器/模拟器鼠标兼容（方便单点测试）
				ProcessMouseFallback(isRideMode, out touchMove, out touchChargeHeld);
			}

			// 叠加蓝牙/USB 实体手柄与键盘方向输入（无外设时均为 0）
			Vector2 hwMove = ReadHardwareGamepad(isRideMode, out bool hwChargeHeld);

			moveVector = (touchMove.sqrMagnitude >= hwMove.sqrMagnitude) ? touchMove : hwMove;
			chargeHeld = touchChargeHeld || hwChargeHeld;
			chargeJustReleased = prevChargeHeld && !chargeHeld;
		}

		private void UpdateLayoutMetrics()
		{
			int w = Screen.width;
			int h = Screen.height;
			Rect safe = Screen.safeArea;
			if (safe.width <= 0f || safe.height <= 0f)
			{
				safe = new Rect(0f, 0f, w, h);
			}

			float unit = Mathf.Min(h, w * 0.6f);
			joyBaseRadius = unit * 0.130f;
			joyKnobRadius = joyBaseRadius * 0.44f;
			joyMaxTravel = joyBaseRadius * 0.70f;

			// 闲置左摇杆柔和罗盘位置（左下安全区，位于宠物图标下方）
			idleJoyCenter = new Vector2(
				safe.x + unit * 0.20f,
				safe.y + unit * 0.22f
			);

			// 精确计算 3:2 技能竖栏（5 槽位）的左右物理像素边界，确保右下 3 枚勋章按键 100% 不与最底技能槽重叠
			float skillRightX = ScreenAdapter.ViewportX + ScreenAdapter.ViewportWidth * 0.996f;
			float skillLeftX = ScreenAdapter.ViewportX + ScreenAdapter.ViewportWidth * 0.932f;
			float rightStrip = safe.xMax - skillRightX;

			dodgeRadius = unit * 0.082f;
			chargeRadius = unit * 0.064f;
			grabRadius = unit * 0.064f;

			// 主键「闪避」贴靠右下拇指自然落点
			dodgeCenter = new Vector2(
				safe.xMax - dodgeRadius - unit * 0.022f,
				safe.y + dodgeRadius + unit * 0.078f
			);

			// 「擒拿」位于「闪避」正上方，完全处于右侧宽屏带内并与闪避留出清晰呼吸间距
			grabCenter = new Vector2(
				safe.xMax - grabRadius - unit * 0.026f,
				dodgeCenter.y + dodgeRadius + grabRadius + unit * 0.038f
			);

			// 「蓄力」位于「闪避」左下方；宽屏优先严格排在 5 号技能槽右侧（保留清晰间距），窄屏自动避让至技能槽左侧
			float minChargeRightOfSkills = skillRightX + chargeRadius + unit * 0.022f;
			float desiredChargeX = dodgeCenter.x - unit * 0.168f;
			float chargeY = safe.y + chargeRadius + unit * 0.020f;
			if (rightStrip >= (dodgeRadius * 2f + chargeRadius * 2f + unit * 0.048f))
			{
				chargeCenter = new Vector2(Mathf.Max(desiredChargeX, minChargeRightOfSkills), chargeY);
			}
			else
			{
				chargeCenter = new Vector2(skillLeftX - chargeRadius - unit * 0.024f, chargeY);
			}

			// 马战「跳跃」大号勋章键
			jumpRadius = unit * 0.092f;
			jumpCenter = new Vector2(
				safe.xMax - jumpRadius - unit * 0.045f,
				safe.y + jumpRadius + unit * 0.075f
			);
		}

		private void ProcessMultiTouch(bool isRideMode, out Vector2 touchMove, out bool touchChargeHeld)
		{
			touchMove = Vector2.zero;
			touchChargeHeld = false;

			bool joySeen = false;
			bool dodgeSeen = false;
			bool chargeSeen = false;
			bool grabSeen = false;
			bool jumpSeen = false;

			int count = Input.touchCount;
			for (int i = 0; i < count; i++)
			{
				Touch t = Input.GetTouch(i);
				int id = t.fingerId;
				Vector2 pos = t.position;
				bool ended = (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled);

				if (t.phase == TouchPhase.Began)
				{
					// 1. 优先判定右手动作按钮
					if (isRideMode)
					{
						if (jumpFingerId == -1 && IsInsideCircle(pos, jumpCenter, jumpRadius * 1.18f))
						{
							jumpFingerId = id;
							jumpPending = true;
							jumpSeen = true;
							continue;
						}
					}
					else
					{
						if (dodgeFingerId == -1 && IsInsideCircle(pos, dodgeCenter, dodgeRadius * 1.18f))
						{
							dodgeFingerId = id;
							dodgePending = true;
							dodgeSeen = true;
							continue;
						}
						if (chargeFingerId == -1 && IsInsideCircle(pos, chargeCenter, chargeRadius * 1.22f))
						{
							chargeFingerId = id;
							chargeSeen = true;
							touchChargeHeld = true;
							if (activeHero != null && activeHero.IsExQteActive)
							{
								exQteTapPending = true;
							}
							continue;
						}
						if (grabFingerId == -1 && IsInsideCircle(pos, grabCenter, grabRadius * 1.20f))
						{
							grabFingerId = id;
							grabPending = true;
							grabSeen = true;
							continue;
						}
					}

					// 2. 透传检测战斗 3D HUD 图标（技能槽、副将切换、副将技、宠物技能、暂停键）
					//    支持左手持续拉摇杆的同时，右手任意手指独立点击技能与暂停！
					if (!isRideMode && activeHero != null && activeHero.TryTriggerHudIconAt(pos))
					{
						continue;
					}

					// 3. EX QTE 窗口期间点击右半屏空白处也可顺手触发二段/三段追击
					if (!isRideMode && activeHero != null && activeHero.IsExQteActive && pos.x >= Screen.width * 0.50f)
					{
						exQteTapPending = true;
						continue;
					}

					// 4. 左半屏空白区域：浮动生成虚拟摇杆（避开顶部血条/等级栏）
					if (joyFingerId == -1 && pos.x < Screen.width * 0.54f && pos.y < Screen.height * 0.80f)
					{
						joyFingerId = id;
						joyOrigin = ClampJoystickOrigin(pos);
						joyKnobPos = joyOrigin;
						joySeen = true;
						continue;
					}
				}
				else
				{
					if (id == joyFingerId)
					{
						if (ended)
						{
							joyFingerId = -1;
						}
						else
						{
							joySeen = true;
							touchMove = EvaluateFloatingJoystick(pos);
						}
					}
					else if (id == dodgeFingerId)
					{
						if (ended) dodgeFingerId = -1;
						else dodgeSeen = true;
					}
					else if (id == chargeFingerId)
					{
						if (ended) chargeFingerId = -1;
						else
						{
							chargeSeen = true;
							touchChargeHeld = true;
						}
					}
					else if (id == grabFingerId)
					{
						if (ended) grabFingerId = -1;
						else grabSeen = true;
					}
					else if (id == jumpFingerId)
					{
						if (ended) jumpFingerId = -1;
						else jumpSeen = true;
					}
				}
			}

			if (!joySeen) joyFingerId = -1;
			if (!dodgeSeen) dodgeFingerId = -1;
			if (!chargeSeen) chargeFingerId = -1;
			if (!grabSeen) grabFingerId = -1;
			if (!jumpSeen) jumpFingerId = -1;
		}

		private void ProcessMouseFallback(bool isRideMode, out Vector2 touchMove, out bool touchChargeHeld)
		{
			touchMove = Vector2.zero;
			touchChargeHeld = false;

			Vector2 pos = Input.mousePosition;
			if (Input.GetMouseButtonDown(0))
			{
				if (isRideMode)
				{
					if (IsInsideCircle(pos, jumpCenter, jumpRadius * 1.18f))
					{
						jumpFingerId = -2;
						jumpPending = true;
						return;
					}
				}
				else
				{
					if (IsInsideCircle(pos, dodgeCenter, dodgeRadius * 1.18f))
					{
						dodgeFingerId = -2;
						dodgePending = true;
						return;
					}
					if (IsInsideCircle(pos, chargeCenter, chargeRadius * 1.22f))
					{
						chargeFingerId = -2;
						touchChargeHeld = true;
						if (activeHero != null && activeHero.IsExQteActive)
						{
							exQteTapPending = true;
						}
						return;
					}
					if (IsInsideCircle(pos, grabCenter, grabRadius * 1.20f))
					{
						grabFingerId = -2;
						grabPending = true;
						return;
					}
					if (activeHero != null && activeHero.TryTriggerHudIconAt(pos))
					{
						return;
					}
					if (activeHero != null && activeHero.IsExQteActive && pos.x >= Screen.width * 0.50f)
					{
						exQteTapPending = true;
						return;
					}
				}

				if (pos.x < Screen.width * 0.54f && pos.y < Screen.height * 0.80f)
				{
					mouseJoyActive = true;
					joyOrigin = ClampJoystickOrigin(pos);
					joyKnobPos = joyOrigin;
				}
			}
			else if (Input.GetMouseButton(0))
			{
				if (mouseJoyActive)
				{
					touchMove = EvaluateFloatingJoystick(pos);
				}
				else if (chargeFingerId == -2)
				{
					touchChargeHeld = true;
				}
			}
			else if (Input.GetMouseButtonUp(0))
			{
				mouseJoyActive = false;
				if (dodgeFingerId == -2) dodgeFingerId = -1;
				if (chargeFingerId == -2) chargeFingerId = -1;
				if (grabFingerId == -2) grabFingerId = -1;
				if (jumpFingerId == -2) jumpFingerId = -1;
			}
		}

		private Vector2 ClampJoystickOrigin(Vector2 pos)
		{
			Rect safe = Screen.safeArea;
			if (safe.width <= 0f || safe.height <= 0f)
			{
				safe = new Rect(0f, 0f, Screen.width, Screen.height);
			}
			float pad = joyBaseRadius * 0.85f;
			float x = Mathf.Clamp(pos.x, safe.x + pad, Screen.width * 0.48f);
			float y = Mathf.Clamp(pos.y, safe.y + pad, Screen.height * 0.72f);
			return new Vector2(x, y);
		}

		private Vector2 EvaluateFloatingJoystick(Vector2 fingerPos)
		{
			Vector2 delta = fingerPos - joyOrigin;
			float dist = delta.magnitude;

			// 动态柔和跟随：当手指拉出外圈时，底盘轻柔跟随以消除 180° 反向折返死区
			float followThreshold = joyMaxTravel * 1.20f;
			if (dist > followThreshold)
			{
				Vector2 shift = delta.normalized * (dist - followThreshold);
				joyOrigin = ClampJoystickOrigin(joyOrigin + shift);
				delta = fingerPos - joyOrigin;
				dist = delta.magnitude;
			}

			if (dist < joyMaxTravel * 0.12f)
			{
				joyKnobPos = joyOrigin + delta;
				return Vector2.zero;
			}

			Vector2 clamped = (dist > joyMaxTravel) ? (delta.normalized * joyMaxTravel) : delta;
			joyKnobPos = joyOrigin + clamped;
			return clamped / joyMaxTravel;
		}

		private Vector2 ReadHardwareGamepad(bool isRideMode, out bool hwChargeHeld)
		{
			hwChargeHeld = false;
			float hx = Input.GetAxisRaw("Horizontal");
			float hy = Input.GetAxisRaw("Vertical");
			Vector2 axis = new Vector2(hx, hy);
			if (axis.sqrMagnitude > 1f)
			{
				axis.Normalize();
			}
			if (axis.magnitude < 0.18f)
			{
				axis = Vector2.zero;
			}

			if (isRideMode)
			{
				if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0))
				{
					jumpPending = true;
				}
			}
			else
			{
				// 闪避：手柄 B/RB 或键盘 Space/K
				if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.K)
					|| Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetKeyDown(KeyCode.JoystickButton5))
				{
					dodgePending = true;
				}
				// EX 蓄力/QTE：手柄 A/X 或键盘 J
				if (Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.JoystickButton0))
				{
					hwChargeHeld = true;
				}
				if (Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.JoystickButton0))
				{
					if (activeHero != null && activeHero.IsExQteActive)
					{
						exQteTapPending = true;
					}
				}
				// 擒拿：手柄 Y/X 或键盘 L
				if (Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.JoystickButton2) || Input.GetKeyDown(KeyCode.JoystickButton3))
				{
					grabPending = true;
				}
			}
			return axis;
		}

		private static bool IsInsideCircle(Vector2 pt, Vector2 center, float radius)
		{
			return (pt - center).sqrMagnitude <= radius * radius;
		}

		private void OnGUI()
		{
			if (Event.current.type != EventType.Repaint || !IsActiveInGameplay)
			{
				return;
			}
			EnsureTextures();
			EnsureStyles();

			GUI.depth = 10;
			GUI.matrix = Matrix4x4.identity;

			int lang = PlayerPrefs.GetInt("language", 1);
			bool isRideMode = (activeHorse != null && activeHorse.isActiveAndEnabled && activeHorse.IsGamepadControllable)
				&& (activeHero == null || !activeHero.isActiveAndEnabled || !activeHero.IsGamepadControllable);

			// 1. 绘制左手国风罗盘浮动摇杆（按下时随手指浮现并点亮方向光弧，闲置时低透明度柔和提示）
			bool joyActive = (joyFingerId != -1 || mouseJoyActive);
			Vector2 drawOrigin = joyActive ? joyOrigin : idleJoyCenter;
			Vector2 drawKnob = joyActive ? joyKnobPos : idleJoyCenter;
			float baseAlpha = joyActive ? 0.88f : 0.34f;
			float knobAlpha = joyActive ? 0.96f : 0.42f;

			DrawCenteredCircle(drawOrigin, joyBaseRadius, joyBaseTex, new Color(1f, 1f, 1f, baseAlpha));
			if (joyActive && moveVector.sqrMagnitude > 0.02f && joyDirGlowTex != null)
			{
				// 根据推动角度动态旋转金色方向光弧（贴图默认朝上 +Y）
				float angleDeg = Mathf.Atan2(moveVector.x, moveVector.y) * Mathf.Rad2Deg;
				Matrix4x4 prevMat = GUI.matrix;
				Vector2 pivot = new Vector2(drawOrigin.x, Screen.height - drawOrigin.y);
				GUIUtility.RotateAroundPivot(angleDeg, pivot);
				DrawCenteredCircle(drawOrigin, joyBaseRadius * 1.03f, joyDirGlowTex, new Color(1f, 1f, 1f, Mathf.Clamp01(moveVector.magnitude) * 0.92f));
				GUI.matrix = prevMat;
			}
			DrawCenteredCircle(drawKnob, joyKnobRadius, joyKnobTex, new Color(1f, 1f, 1f, knobAlpha));

			// 2. 绘制右手国风精工勋章动作按钮
			if (isRideMode)
			{
				bool pressed = (jumpFingerId != -1);
				DrawMedallionButton(
					jumpCenter,
					jumpRadius,
					btnJumpTex,
					(lang == 1) ? "跳跃" : "JUMP",
					null,
					true,
					pressed,
					false
				);
			}
			else if (activeHero != null)
			{
				bool canDodge = activeHero.CanGamepadDodge;
				bool canCharge = activeHero.CanGamepadCharge;
				bool isQte = activeHero.IsExQteActive;
				bool canGrab = activeHero.CanGamepadGrab;
				bool isGeneral = activeHero.IsGeneralActive;

				// 「闪避」主勋章键
				DrawMedallionButton(
					dodgeCenter,
					dodgeRadius,
					btnDodgeTex,
					(lang == 1) ? "闪避" : "ROLL",
					null,
					canDodge,
					dodgeFingerId != -1,
					false
				);

				// 副将出战时不具备夏侯惇 EX 蓄力与擒拿，仅在主角时显示以保持界面清爽
				if (!isGeneral)
				{
					string chargeTitle = isQte
						? ((lang == 1) ? "追击!" : "EX!")
						: ((lang == 1) ? "蓄力" : "EX");
					DrawMedallionButton(
						chargeCenter,
						chargeRadius,
						btnChargeTex,
						chargeTitle,
						null,
						canCharge || isQte || chargeHeld,
						chargeFingerId != -1 || chargeHeld,
						isQte
					);

					string grabSub = canGrab ? null : "SP50";
					DrawMedallionButton(
						grabCenter,
						grabRadius,
						btnGrabTex,
						(lang == 1) ? "擒拿" : "GRAB",
						grabSub,
						canGrab,
						grabFingerId != -1,
						false
					);
				}
			}

			GUI.color = Color.white;
		}

		private void DrawMedallionButton(
			Vector2 screenCenter,
			float radius,
			Texture2D medallionTex,
			string title,
			string subText,
			bool ready,
			bool pressed,
			bool pulseHighlight)
		{
			float pulse = pulseHighlight ? (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 18f)) : 0f;
			float scale = pressed ? 0.91f : (pulseHighlight ? (1.0f + 0.06f * pulse) : 1.0f);
			float r = radius * scale;

			// 图标贴图自带 89.5% 金属边框与柔和投影，稍微外扩 1.12x 让视觉主体与触控半径一致
			float drawR = r * 1.12f;
			Color tint = ready
				? (pressed ? new Color(1.0f, 0.96f, 0.86f, 0.98f) : new Color(1f, 1f, 1f, 0.92f))
				: new Color(0.55f, 0.57f, 0.62f, 0.64f);

			DrawCenteredCircle(screenCenter, drawR, medallionTex, tint);

			if ((pressed || pulseHighlight) && btnPressedGlowTex != null)
			{
				float glowAlpha = pressed ? 0.85f : (0.45f + 0.55f * pulse);
				DrawCenteredCircle(screenCenter, drawR * 1.06f, btnPressedGlowTex, new Color(1f, 1f, 1f, glowAlpha));
			}

			// 文字排布在勋章下半部专属铭文区，避免遮挡上半部图标徽记
			float guiX = screenCenter.x - r;
			float guiY = (Screen.height - screenCenter.y) - r;
			Color textCol = ready
				? (pulseHighlight ? new Color(1.0f, 0.96f, 0.68f, 1f) : new Color(0.99f, 0.95f, 0.84f, 0.96f))
				: new Color(0.76f, 0.78f, 0.82f, 0.62f);

			if (!string.IsNullOrEmpty(subText))
			{
				Rect titleRect = new Rect(guiX, guiY + r * 1.06f, r * 2f, r * 0.52f);
				Rect subRect = new Rect(guiX, guiY + r * 1.44f, r * 2f, r * 0.36f);
				DrawShadowedLabel(titleRect, title, labelStyle, textCol);
				DrawShadowedLabel(subRect, subText, subLabelStyle, new Color(1.0f, 0.82f, 0.45f, 0.88f));
			}
			else
			{
				Rect titleRect = new Rect(guiX, guiY + r * 1.15f, r * 2f, r * 0.58f);
				DrawShadowedLabel(titleRect, title, labelStyle, textCol);
			}
		}

		private void DrawCenteredCircle(Vector2 screenCenter, float radius, Texture2D tex, Color color)
		{
			if (tex == null)
			{
				return;
			}
			float guiY = Screen.height - screenCenter.y;
			Rect r = new Rect(screenCenter.x - radius, guiY - radius, radius * 2f, radius * 2f);
			GUI.color = color;
			GUI.DrawTexture(r, tex);
		}

		private static void DrawShadowedLabel(Rect rect, string text, GUIStyle style, Color color)
		{
			GUI.color = new Color(0f, 0f, 0f, color.a * 0.88f);
			GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), text, style);
			GUI.color = color;
			GUI.Label(rect, text, style);
		}

		private void EnsureStyles()
		{
			int targetSize = Mathf.Clamp(Mathf.RoundToInt(Mathf.Min(Screen.height, Screen.width * 0.6f) * 0.025f), 17, 42);
			if (labelStyle != null && cachedFontSize == targetSize && (cachedUiFont == null || labelStyle.font == cachedUiFont))
			{
				return;
			}
			cachedFontSize = targetSize;
			labelStyle = new GUIStyle(GUI.skin.label);
			labelStyle.alignment = TextAnchor.MiddleCenter;
			labelStyle.fontSize = targetSize;
			labelStyle.fontStyle = FontStyle.Bold;
			labelStyle.normal.textColor = Color.white;
			if (cachedUiFont != null)
			{
				labelStyle.font = cachedUiFont;
			}

			subLabelStyle = new GUIStyle(labelStyle);
			subLabelStyle.fontSize = Mathf.Max(13, Mathf.RoundToInt(targetSize * 0.62f));
		}

		private void EnsureTextures()
		{
			if (assetsLoaded)
			{
				return;
			}
			assetsLoaded = true;
			joyBaseTex = Resources.Load<Texture2D>("Gamepad/joy_base");
			joyDirGlowTex = Resources.Load<Texture2D>("Gamepad/joy_dir_glow");
			joyKnobTex = Resources.Load<Texture2D>("Gamepad/joy_knob");
			btnDodgeTex = Resources.Load<Texture2D>("Gamepad/btn_medallion_dodge");
			btnChargeTex = Resources.Load<Texture2D>("Gamepad/btn_medallion_charge");
			btnGrabTex = Resources.Load<Texture2D>("Gamepad/btn_medallion_grab");
			btnJumpTex = Resources.Load<Texture2D>("Gamepad/btn_medallion_jump");
			btnPressedGlowTex = Resources.Load<Texture2D>("Gamepad/btn_pressed_glow");
		}
	}
}
