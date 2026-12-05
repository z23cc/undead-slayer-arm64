using UnityEngine;

public class UI_intro : MonoBehaviour
{
	private const int MAXPET = 2;

	private const int MAXSKILL = 20;

	private const int MAXWORK = 2;

	private const int MAXGENERAL = 12;

	private const int MAXGENERALPOOL = 30;

	private const int MAXTREASURE = 24;

	private const int MAXSTAGE = 90;

	private int iscontinue;

	private float vol_bgm;

	private float vol_master;

	private int language;

	private bool guion;

	private bool option;

	private bool slideon;

	private bool slideon2;

	public Texture2D bg_pause;

	public Texture2D bg_option;

	public Texture2D ico_slide;

	public Texture2D bi;

	public Texture2D pop_blank;

	public Texture2D cl_over15;

	public Texture2D cl_vioence;

	public GUISkin basicSkin;

	public GUIStyle bt_start;

	public GUIStyle bt_new;

	public GUIStyle bt_yesno;

	public GUIStyle bar_slide;

	public GUIStyle sel_lang;

	public GUIStyle bt_hangame;

	public GUIStyle bt_menu;

	public GUIStyle bt_comic;

	public GUIStyle bt_cgp;

	private bool warning;

	private bool classmark;

	private Color transalpha;

	private int[] negative = new int[20];

	private int gamenumber;

	private int coin;

	private int jade;

	private string userdata;

	private void Start()
	{
		Input.multiTouchEnabled = false;
		gamenumber = Crypto.gameNo;
		Application.targetFrameRate = 60;
		vol_master = PlayerPrefs.GetFloat("vol_master");
		AudioListener.volume = vol_master;
		iscontinue = PlayerPrefs.GetInt("IsContinue");
		if (iscontinue > 0)
		{
			vol_bgm = PlayerPrefs.GetFloat("vol_bgm");
			base.GetComponent<AudioSource>().volume = vol_bgm;
			language = PlayerPrefs.GetInt("language");
		}
		else
		{
			if (Application.systemLanguage == SystemLanguage.Chinese || Application.systemLanguage == SystemLanguage.ChineseSimplified || Application.systemLanguage == SystemLanguage.ChineseTraditional)
			{
				language = 1;
			}
			else
			{
				language = 0;
			}
			PlayerPrefs.SetInt("language", language);
		}
		TextAsset textAsset = Resources.Load("hsp_version") as TextAsset;
		string text = textAsset != null ? textAsset.text : "1.0";
	}

	private void Update()
	{
		if (guion)
		{
			transalpha = Color.Lerp(transalpha, Color.white, Time.deltaTime * 3f);
		}
	}

	public void InitStat()
	{
		for (int i = 0; i < 20; i++)
		{
			negative[i] = -2;
		}
		PlayerPrefs.SetString("notice", "If key and value are modified, application data will be crashed or initialized.");
		PlayerPrefs.SetFloat("vol_bgm", 1f);
		Crypto.Save_int_key("camfov", 0);
		Crypto.Save_int_key("cashshopkind", 0);
		PlayerPrefsX.SetVector3("uiCampos", new Vector3(0f, 0.6f, 1f));
		PlayerPrefs.SetInt("IsContinue", 0);
		Crypto.Save_int_key("n47", 1);
		Crypto.Save_int_key("n11", 0);
		Crypto.Save_int_key("n17", 1200);
		Crypto.Save_int_key("n24", 5);
		Crypto.Save_int_key("n09", 4);
		Crypto.Save_int_key("n03", 3);
		Crypto.Save_int_key("n42", 3);
		Crypto.Save_int_key("n06", -1);
		Crypto.Save_int_key("n10", 0);
		Crypto.Save_int_key("n12", 1);
		Crypto.Save_int_key("n16", 3);
		Crypto.Save_int_key("n14", 0);
		PlayerPrefsX.SetIntArray("n15", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("n18", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("n40", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("n20", default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("n22", negative);
		PlayerPrefsX.SetIntArray("n23", default(int), default(int));
		PlayerPrefsX.SetIntArray("n27", default(int), default(int));
		PlayerPrefsX.SetIntArray("n25", default(int), default(int));
		Crypto.Save_int_key("n08", 1);
		Crypto.Save_int_key("n21", 1);
		Crypto.Save_int_key("n28", 1);
		Crypto.Save_int_key("n26", 100);
		Crypto.Save_int_key("n30", 1);
		Crypto.Save_int_key("n32", 5);
		Crypto.Save_int_key("n05", 0);
		Crypto.Save_int_key("n44", 0);
		Crypto.Save_int_key("n43", 0);
		PlayerPrefsX.SetIntArray("n13", 12707979, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
		PlayerPrefsX.SetIntArray("n33", 100, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
		PlayerPrefsX.SetIntArray("n29", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("n36", default(int), default(int), default(int), default(int), default(int), default(int));
		Crypto.Save_int_key("cur_general", 0);
		Crypto.Save_int_key("n34", 0);
		Crypto.Save_int_key("n31", 10);
		Crypto.Save_int_key("n04", 8);
		Crypto.Save_int_key("n35", 2);
		Crypto.Save_int_key("n38", 0);
		Crypto.Save_int_key("cur_stage_index", 0);
		Crypto.Save_int_key("play_kind", 0);
		Crypto.Save_int_key("n37", -1);
		Crypto.Save_int_key("n46", 3);
		Crypto.Save_int_key("generalsearch", 0);
		Crypto.Save_int_key("caveplay", 0);
		Crypto.Save_int_key("perfectplay", 0);
		PlayerPrefsX.SetIntArray("skill_slot", -1, -1, -1, -1, -1);
		PlayerPrefsX.SetIntArray("n41", 10540, 0, 0, 0, 0, 0, 16040599, 17042599, 18041599, 19041599, 20040599, 21043599, 22042599, 23043599, 24040599, 25046599, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
		PlayerPrefsX.SetIntArray("n45", 10000, 0, 0, 0, 0, 0, 151407, 152408, 153409, 301410, 302411, 303412, 501413, 502414, 503415, 704416, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
		PlayerPrefsX.SetIntArray("n19", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("n39", 1, 0, 0, 0, 0);
		PlayerPrefsX.SetIntArray("treasure", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		int[] array = new int[30];
		array[27] = 1;
		PlayerPrefsX.SetIntArray("staff", array);
		PlayerPrefsX.SetIntArray("archive", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("bosskill", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("skill_use", default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int), default(int));
		PlayerPrefsX.SetIntArray("pet_skill_use", default(int), default(int));
		Crypto.Save_int_key("enemykill", 0);
		Crypto.Save_int_key("grappling", 0);
		Crypto.Save_int_key("exattack", 0);
		Crypto.Save_int_key("death", 0);
		Crypto.Save_int_key("resurrection", 0);
		Crypto.Save_int_key("dropjade", 0);
		Crypto.Save_int_key("dropcoin", 0);
		Crypto.Save_int_key("changelevel", 0);
		Crypto.Save_int_key("storycutin", 2);
		Crypto.Save_int_key("tutorial", 0);
		Crypto.Save_int_key("cashing", 0);
		TimeControl.EraseAll();
		PurchaseLog.FileCreat();
		warning = false;
		Application.LoadLevel("Story");
	}

	public void StartGUI()
	{
		guion = true;
	}

	private void OnGUI()
	{
		GUI.skin = basicSkin;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3((float)Screen.width / 960f, (float)Screen.height / 640f, 1f));
		if (classmark)
		{
			GUI.DrawTexture(Crypto.Rect2(330f, 0f, 64f, 64f), cl_over15);
			GUI.DrawTexture(Crypto.Rect2(384f, 0f, 64f, 64f), cl_vioence);
		}
		if (!guion)
		{
			return;
		}
		GUI.enabled = true;
		GUI.color = transalpha;
		GUI.DrawTexture(Crypto.Rect2(80f, 20f, 300f, 150f), bi);
		if (transalpha.a < 0.9f)
		{
			return;
		}
		GUI.color = Color.white;
		if (warning || option)
		{
			GUI.enabled = false;
		}
		if (iscontinue == 0)
		{
			if (GUI.Button(Crypto.Rect2(160f, 216f, 160f, 40f), Language.intxt[language, 57], bt_start))
			{
				InitStat();
			}
		}
		else
		{
			if (GUI.Button(Crypto.Rect2(6f, 286f, 32f, 32f), string.Empty, bt_new))
			{
				warning = true;
			}
			else if (GUI.Button(Crypto.Rect2(160f, 216f, 160f, 40f), Language.intxt[language, 58], bt_start))
			{
				if (iscontinue < 3)
				{
					iscontinue = 3;
					Crypto.Save_int_key("n46", 3);
					PlayerPrefs.SetInt("IsContinue", 3);
					int num = Crypto.Load_int_key("n07");
					if (num > 99)
					{
						num = 99 + (num - 99) / 100;
						num = Mathf.Min(num, 199);
					}
					Crypto.Save_int_key("n47", num);
				}
				TimeControl.InitStart();
				Application.LoadLevel("Map");
			}
			GUI.Label(Crypto.Rect2(14f, 286f, 128f, 32f), Language.intxt[language, 57], "txt12_r");
		}
		if (option)
		{
			GUI.enabled = true;
			if (slideon)
			{
				vol_bgm = (Input.mousePosition.x * (480f / (float)Screen.width) - 214f) / 126f;
				vol_bgm = Mathf.Clamp(vol_bgm, 0f, 1f);
			}
			else if (slideon2)
			{
				vol_master = (Input.mousePosition.x * (480f / (float)Screen.width) - 214f) / 126f;
				vol_master = Mathf.Clamp(vol_master, 0f, 1f);
			}
			GUI.DrawTexture(Crypto.Rect2(0f, 0f, 480f, 320f), bg_pause);
			GUI.DrawTexture(Crypto.Rect2(112f, 85f, 256f, 256f), bg_option);
			GUI.Label(Crypto.Rect2(128f, 108f, 70f, 16f), Language.intxt[language, 302], "txt12_w");
			GUI.Label(Crypto.Rect2(128f, 143f, 70f, 16f), Language.intxt[language, 244], "txt12_w");
			GUI.Label(Crypto.Rect2(128f, 180f, 70f, 16f), Language.intxt[language, 245], "txt12_w");
			if (GUI.Button(Crypto.Rect2(212f, 172f, 128f, 32f), Language.intxt[language, 246], sel_lang))
			{
				language = (language + 1) % 2;
				PlayerPrefs.SetInt("language", language);
			}
			if (GUI.RepeatButton(Crypto.Rect2(200f, 101f, 152f, 32f), string.Empty, bar_slide))
			{
				slideon2 = true;
			}
			else if (slideon2)
			{
				AudioListener.volume = vol_master;
				slideon2 = false;
			}
			GUI.DrawTexture(Crypto.Rect2(vol_master * 126f + 206f, 109f, 16f, 16f), ico_slide);
			if (GUI.RepeatButton(Crypto.Rect2(200f, 136f, 152f, 32f), string.Empty, bar_slide))
			{
				slideon = true;
			}
			else if (slideon)
			{
				base.GetComponent<AudioSource>().volume = vol_bgm;
				slideon = false;
			}
			GUI.DrawTexture(Crypto.Rect2(vol_bgm * 126f + 206f, 144f, 16f, 16f), ico_slide);
			if (GUI.Button(Crypto.Rect2(208f, 210f, 64f, 32f), Language.intxt[language, 0], bt_yesno))
			{
				option = false;
				PlayerPrefs.SetFloat("vol_bgm", vol_bgm);
				PlayerPrefs.SetFloat("vol_master", vol_master);
			}
			GUI.enabled = false;
		}
		if (GUI.Button(Crypto.Rect2(442f, 0f, 32f, 32f), string.Empty, bt_menu))
		{
			option = true;
		}
		if (warning)
		{
			GUI.enabled = true;
			GUI.DrawTexture(Crypto.Rect2(112f, 110f, 256f, 128f), pop_blank);
			GUI.Label(Crypto.Rect2(120f, 140f, 240f, 40f), Language.intxt[language, 48], "txt12_0");
			if (GUI.Button(Crypto.Rect2(160f, 192f, 64f, 32f), Language.intxt[language, 0], bt_yesno))
			{
				InitStat();
			}
			else if (GUI.Button(Crypto.Rect2(256f, 192f, 64f, 32f), Language.intxt[language, 3], bt_yesno))
			{
				warning = false;
			}
		}
		GUI.Box(Crypto.Rect2(20f, 264f, 440f, 20f), Language.intxt[language, 380]);
	}
}
