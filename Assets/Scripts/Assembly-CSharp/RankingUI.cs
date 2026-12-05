using UnityEngine;

public class RankingUI : MonoBehaviour
{
	private const int MAXRANKING = 30;

	public Texture2D bg_ranking;

	public Texture2D bg_title;

	public Texture2D bg_title_me;

	public Texture2D icon_key;

	public Texture2D toggle_active;

	public GUIStyle bt_empty;

	public GUIStyle bt_start;

	public GUIStyle bt_back;

	public GUISkin basicSkin;

	private float curMousePosY;

	private float startMousePosY;

	private Vector2 scrollPosition;

	private Vector2 prev_scrollPosition;

	private bool startbtOn;

	private int language;

	private int posX = 112;

	private int posY = 24;

	private bool guion;

	private GameObject ui;

	private short scopemode;

	private RankingManager script_ranking;

	private int key_cave;

	private void Awake()
	{
		language = PlayerPrefs.GetInt("language");
		script_ranking = GameObject.FindWithTag("ranking").GetComponent<RankingManager>();
		if (Application.loadedLevelName == "Map")
		{
			startbtOn = true;
			ui = GameObject.FindWithTag("ui");
			ui.SetActive(false);
			posX = 112;
			posY = 24;
		}
		else
		{
			posX = 112;
			posY = 56;
		}
	}

	private void Start()
	{
	}

	public void RankingOn()
	{
		key_cave = Crypto.Load_int_key("n10");
		if (startbtOn)
		{
			ui.SetActive(false);
		}
		guion = true;
	}

	private void OnGUI()
	{
		if (!guion)
		{
			return;
		}
		GUI.depth = -8;
		GUI.skin = basicSkin;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3((float)Screen.width / 960f, (float)Screen.height / 640f, 1f));
		GUI.DrawTexture(Crypto.Rect2(posX, posY, 256f, 256f), bg_ranking);
		if (Input.anyKeyDown)
		{
			if (Crypto.Rect2(posX, posY + 40, 256f, 142f).Contains(Event.current.mousePosition))
			{
				startMousePosY = Input.mousePosition.y;
				prev_scrollPosition = scrollPosition;
			}
		}
		else if (Input.anyKey && Crypto.Rect2(posX, posY + 40, 256f, 142f).Contains(Event.current.mousePosition))
		{
			curMousePosY = Input.mousePosition.y;
			scrollPosition = prev_scrollPosition + Vector2.up * (curMousePosY - startMousePosY) * (640f / (float)Screen.height);
		}
		if (startbtOn && GUI.Button(Crypto.Rect2(416f, 0f, 64f, 64f), string.Empty, bt_back))
		{
			ui.SetActive(true);
			guion = false;
			GUI.enabled = false;
			return;
		}
		if (script_ranking.loadfinish)
		{
			scrollPosition = GUI.BeginScrollView(Crypto.Rect2(posX, posY + 40, 272f, 142f), scrollPosition, Crypto.Rect2(0f, 0f, 256f, 1080f));
			for (int i = 0; i < 30; i++)
			{
				if (i + 1 == script_ranking.mygrade)
				{
					GUI.DrawTexture(Crypto.Rect2(12f, i * 36, 232f, 36f), bg_title_me);
				}
				else
				{
					GUI.DrawTexture(Crypto.Rect2(12f, i * 36, 232f, 36f), bg_title);
				}
				if (script_ranking.userimg[i] != null)
				{
					GUI.DrawTexture(Crypto.Rect2(40f, i * 36 + 2, 32f, 32f), script_ranking.userimg[i]);
				}
				if (script_ranking.userpoint[i] != 0)
				{
					GUI.Label(Crypto.Rect2(180f, i * 36 + 8, 64f, 16f), string.Empty + script_ranking.userpoint[i], "txt12_w");
				}
				if (script_ranking.username[i] != null)
				{
					GUI.Label(Crypto.Rect2(78f, i * 36 + 8, 64f, 16f), script_ranking.username[i], "txt12_w");
				}
				GUI.Label(Crypto.Rect2(8f, i * 36 + 8, 32f, 16f), string.Empty + (i + 1), "txt12_r");
			}
			GUI.EndScrollView();
			GUI.Label(Crypto.Rect2(posX + 20, posY + 194, 64f, 16f), "(" + Language.intxt[language, 191] + " " + script_ranking.mygrade + ")", "txt12_r");
			GUI.Label(Crypto.Rect2(posX + 154, posY + 194, 80f, 16f), Language.intxt[language, 192] + " " + script_ranking.mypoint, "txt12_w");
		}
		else
		{
			GUI.Label(Crypto.Rect2(posX, posY, 256f, 210f), Language.intxt[language, 303], "txt12_w");
			GUI.enabled = false;
		}
		if (scopemode == 1)
		{
			GUI.DrawTexture(Crypto.Rect2(posX + 6, posY + 4, 128f, 32f), toggle_active);
		}
		else
		{
			GUI.DrawTexture(Crypto.Rect2(posX + 120, posY + 4, 128f, 32f), toggle_active);
		}
		if (GUI.Button(Crypto.Rect2(posX + 6, posY + 4, 128f, 32f), Language.intxt[language, 193], bt_empty))
		{
			scopemode = 1;
		}
		if (GUI.Button(Crypto.Rect2(posX + 120, posY + 4, 128f, 32f), Language.intxt[language, 194], bt_empty))
		{
			scopemode = 0;
		}
		GUI.enabled = true;
		if (!startbtOn)
		{
			return;
		}
		if (key_cave > 0)
		{
			if (GUI.Button(Crypto.Rect2(posX, posY + 224, 256f, 64f), Language.intxt[language, 88], bt_start))
			{
				int num = Crypto.Load_int_key("caveplay");
				num++;
				Crypto.Save_int_key("caveplay", num);
				ui.GetComponent<UI_map>().BattleStart();
				key_cave--;
				Crypto.Save_int_key("n10", key_cave);
				Application.LoadLevel("Loading2");
			}
			GUI.DrawTexture(Crypto.Rect2(posX + 30, posY + 234, 24f, 24f), icon_key);
		}
		else
		{
			GUI.Box(Crypto.Rect2(posX, posY + 224, 256f, 32f), Language.intxt[language, 189]);
		}
	}
}
