using System.IO;
using UnityEngine;

public class UI_cashshop : MonoBehaviour
{
	public GUIStyle bt_empty;

	public GUIStyle bt_yesno;

	public GUIStyle bt_back;

	public GUIStyle bt_history;

	public GUISkin basicSkin;

	public Texture2D prt_shop;

	public Texture2D[] img_jade = new Texture2D[6];

	public Texture2D[] img_coin = new Texture2D[6];

	public Texture2D[] img_pr = new Texture2D[6];

	public Texture2D[] img_weapon = new Texture2D[10];

	public Texture2D[] img_armor = new Texture2D[10];

	public Texture2D[] img_acce = new Texture2D[6];

	public Texture2D[] img_etc = new Texture2D[6];

	public Texture2D[] img_menu = new Texture2D[6];

	private Texture2D icon_gem;

	public Texture2D bg_asset;

	public Texture2D bg_black;

	public Texture2D titlebase;

	public Texture2D icon_jade;

	public Texture2D icon_coin;

	public Texture2D pop_blank2;

	public Texture2D pop_blank3;

	public Texture2D bg_cashlist;

	public Texture2D icon_doller;

	public Texture2D icon_won;

	public Texture2D icon_yen;

	public Texture2D soldout;

	public Texture2D freejade;

	private Texture2D icon_cashcost;

	public Texture2D bg_item;

	public Texture2D bg_item_0;

	public Texture2D[] weapon_kindicon = new Texture2D[3];

	public Texture2D titlebase_w;

	public Texture2D[] txt_amount = new Texture2D[6];

	public Transform weapon_dummy;

	public Transform spine_dummy;

	private short confirm;

	private bool dragOn;

	private bool scrollOn;

	private float dragposX;

	private float prevposX;

	private float currentX;

	private float dragrange;

	private GameObject ui;

	private GameObject ui2;

	private int language;

	private int select_itemidx;

	private int coin;

	private int jade;

	private int linecount = 10;

	private float starttime;

	private float bg_posX_l = -380f;

	private float bg_posX_r = 480f;

	private float icon_posY = 340f;

	private int[] get_jade_amount = new int[6] { 5, 15, 22, 45, 110, 220 };

	private float[] cost_jade = new float[6] { 1.9f, 3.9f, 4.9f, 9.9f, 19.9f, 29.9f };

	private int[] cost_acce = new int[6] { 50, 50, 15, 20, 30, 20 };

	private int[] cost_coin = new int[6] { 10, 20, 40, 80, 160, 320 };

	private int[] goods_coin = new int[6] { 1000, 2100, 4300, 8700, 17700, 36000 };

	private int[] cost_weapon = new int[10];

	private int[] cost_armor = new int[10] { 80, 80, 80, 150, 150, 150, 290, 290, 290, 360 };

	private int[] cost_etc = new int[6] { 3, 1, 5, 9, 0, 0 };

	private string[] itemindex = new string[6];

	private int[] unlock_costume = new int[20];

	private int[] unlock_weapon = new int[20];

	private int[] gem_inven = new int[5];

	private int[] accessory = new int[6];

	private Vector2 scrollPosition = Vector2.zero;

	private Vector2 prev_scrollPosition = Vector2.zero;

	private float startMousePosY;

	private float curMousePosY;

	private bool popupOn;

	private bool freecash;

	private string log_string;

	private short kind_cash;

	private int review;

	private int gameNo;

	private string reviewURL;

	private int cur_weapon = -1;

	private int cur_equip = -1;

	private int selectweapon = -1;

	private int selectequip = -1;

	private int selweapon_meshkind;

	private int selweapon_kind;

	private int selweapon_grade;

	private int selweapon_name;

	private int selweapon_maxatk;

	private int selweapon_minatk;

	private float selweapon_spd;

	private int selweapon_special;

	private int selweapon_special_txt;

	private int selequip_index;

	private int selequip_special;

	private int selequip_hp;

	private Language_Costume script_name;

	private WeaponStat script_weaponstat;

	private Cha_Costume_shop script_costume;

	private Cha_Weapon script_weapon;

	private int[] weapon_seed = new int[26];

	private int[] costume_seed = new int[26];

	private short scene_kind;

	private string st_cashkind = "CNY";

	private int cashing;

	private void Awake()
	{
		script_weaponstat = GetComponent<WeaponStat>();
		script_name = GetComponent<Language_Costume>();
		script_costume = base.transform.GetChild(0).GetChild(0).GetComponent<Cha_Costume_shop>();
		script_weapon = weapon_dummy.GetComponent<Cha_Weapon>();
		cur_equip = Crypto.Load_int_key("n05");
		cur_weapon = Crypto.Load_int_key("n44");
		gameNo = Crypto.gameNo;
	}

	private void OnEnable()
	{
		starttime = Time.realtimeSinceStartup;
		base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, 2f, 2f);
		base.transform.GetChild(0).GetChild(1).position = new Vector3(0f, 2f, 2f);
		unlock_costume = PlayerPrefsX.GetIntArray("n18");
		unlock_weapon = PlayerPrefsX.GetIntArray("n40");
		weapon_seed = PlayerPrefsX.GetIntArray("n41");
		costume_seed = PlayerPrefsX.GetIntArray("n45");
	}

	private void Start()
	{
		dragrange = (float)Screen.height * 0.375f;
		kind_cash = (short)Crypto.Load_int_key("cashshopkind");
		accessory = PlayerPrefsX.GetIntArray("n36");
		language = PlayerPrefs.GetInt("language");
		cashing = Crypto.Load_int_key("cashing");
		st_cashkind = Language.intxt[language, 62];
		if (GameObject.Find("UI_Ingame_GUI") != null)
		{
			ui = GameObject.Find("UI_Ingame_GUI");
			scene_kind = 2;
		}
		else if (Application.loadedLevelName == "Result")
		{
			ui = GameObject.FindWithTag("ui");
			ui2 = GameObject.FindWithTag("dummy");
			scene_kind = 2;
		}
		else
		{
			ui = GameObject.FindWithTag("ui");
		}
		ui.SetActive(false);
		if (ui2 != null)
		{
			ui2.SetActive(false);
		}
		coin = Crypto.Load_int_key("n17");
		jade = Crypto.Load_int_key("n24");
		Time.timeScale = 0f;
		review = Crypto.Load_int_key("n12");
		TextAsset textAsset = Resources.Load("hsp_version") as TextAsset;
		string text = textAsset.text;
		icon_cashcost = icon_doller;
		reviewURL = "https://play.google.com/store/apps/details?id=com.nhncorp.skundeadgr";
		itemindex = new string[6] { "000", "001", "002", "003", "004", "005" };
		for (int i = 0; i < 10; i++)
		{
			cost_weapon[i] = script_weaponstat.Cost_only(weapon_seed[i + 6]);
		}
		SetUpWeapon(weapon_seed[cur_weapon]);
		SetUpArmor(costume_seed[cur_equip]);
		selectequip = cur_equip - 6;
		script_weapon.SetWeapon(selweapon_meshkind, selweapon_kind);
		for (int j = 0; j < spine_dummy.GetChildCount(); j++)
		{
			spine_dummy.GetChild(j).gameObject.layer = 2;
		}
	}

	public void OnBillingResult(string result)
	{
		Debug.Log("BillingResult=" + result);
		string[] array = result.Split('|');
		if ("1" == array[1])
		{
			ItemDelivery(array[0]);
			CmBillingAndroid.Instance.SyncFeeInfo(array[0], "wlss");
		}
		else if (!("3" == array[1]))
		{
		}
	}

	public void SetUpWeapon(int _index)
	{
		script_weaponstat.SetStat(_index);
		selweapon_meshkind = script_weaponstat.weapon_meshkind;
		selweapon_kind = script_weaponstat.weapon_kind;
		selweapon_grade = script_weaponstat.weapon_grade;
		selweapon_name = script_weaponstat.weapon_name;
		selweapon_maxatk = script_weaponstat.weapon_maxatk;
		selweapon_minatk = script_weaponstat.weapon_minatk;
		selweapon_spd = script_weaponstat.weapon_spd;
		selweapon_special = script_weaponstat.weapon_special;
		selweapon_special_txt = script_weaponstat.weapon_special_txt;
	}

	public void SetUpArmor(int _index)
	{
		selequip_index = _index % 100;
		_index /= 100;
		int[] array = new int[2];
		for (int i = 0; i < 2; i++)
		{
			array[i] = _index % 10;
			_index /= 10;
		}
		selequip_special = array[1];
		selequip_hp = _index;
	}

	private void OnApplicationPause()
	{
		if (review < 0)
		{
			review = 0;
			Crypto.Save_int_key("n12", 0);
			jade += 2;
			Crypto.Property_change(2, true);
		}
	}

	public void Test_CashBuy()
	{
		jade += get_jade_amount[select_itemidx];
		Crypto.Save_int_key("n24", jade);
	}

	public void ItemDelivery(string _itemindex)
	{
		for (int i = 0; i < 6; i++)
		{
			if (itemindex[i] == _itemindex)
			{
				cashing += (int)(cost_jade[i] + 0.1f);
				Crypto.Save_int_key("cashing", cashing);
				jade += get_jade_amount[i];
				Crypto.Property_change(get_jade_amount[i], true);
				PurchaseLog.LogOn(Language.intxt[language, 233] + " (" + get_jade_amount[i] + ")\t" + cost_jade[i] + st_cashkind);
				break;
			}
		}
	}

	private void Update()
	{
		bg_posX_l = Mathf.MoveTowards(bg_posX_l, -64f, (Time.realtimeSinceStartup - starttime) * 500f);
		bg_posX_r = Mathf.MoveTowards(480f, 0f, (Time.realtimeSinceStartup - starttime) * 1500f);
		icon_posY = Mathf.MoveTowards(340f, 230f, (Time.realtimeSinceStartup - starttime) * 500f);
		if (Input.GetMouseButtonDown(0))
		{
			if (Input.mousePosition.y < dragrange)
			{
				dragOn = true;
				prevposX = Input.mousePosition.x;
				currentX = dragposX;
			}
		}
		else if (Input.GetMouseButtonUp(0))
		{
			dragOn = false;
			scrollOn = false;
		}
		if (dragOn)
		{
			if (Mathf.Abs(Input.mousePosition.x - prevposX) > 8f)
			{
				scrollOn = true;
			}
			dragposX = (Input.mousePosition.x - prevposX) * (480f / (float)Screen.width) + currentX;
			dragposX = Mathf.Min(dragposX, 0f);
			dragposX = Mathf.Max(dragposX, -300f);
		}
	}

	private void OnGUI()
	{
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3((float)Screen.width / 960f, (float)Screen.height / 640f, 1f));
		GUI.skin = basicSkin;
		GUI.depth = -10;
		GUI.DrawTexture(Crypto.Rect2(112f, 0f, 256f, 32f), bg_asset);
		GUI.Label(Crypto.Rect2(146f, 6f, 80f, 14f), string.Empty + coin, "txt12_w");
		GUI.Label(Crypto.Rect2(280f, 6f, 64f, 14f), string.Empty + jade, "txt12_w");
		GUI.DrawTexture(Crypto.Rect2(bg_posX_l, 0f, 320f, 320f), prt_shop);
		if (confirm > 0)
		{
			GUI.enabled = false;
		}
		if (kind_cash == 0)
		{
			GUI.DrawTexture(Crypto.Rect2(200f, 84f, 256f, 256f), pop_blank3);
			for (short num = 0; num < 6; num++)
			{
				GUI.DrawTexture(Crypto.Rect2(220 + 76 * (num % 3), 116 + 90 * (num / 3), 64f, 64f), img_menu[num]);
				if (GUI.Button(Crypto.Rect2(220 + 76 * (num % 3), 116 + 90 * (num / 3), 64f, 64f), string.Empty, bt_empty))
				{
					starttime = Time.realtimeSinceStartup;
					kind_cash = (short)(num + 1);
					if (kind_cash == 4)
					{
						popupOn = true;
						if (cur_weapon >= 6)
						{
							selectweapon = cur_weapon - 6;
						}
						base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, -0.1f, -2f);
						base.transform.GetChild(0).GetChild(1).position = new Vector3(-0.6f, 0.3f, -3f);
						base.transform.GetChild(0).GetChild(0).forward = -Vector3.forward;
					}
					else if (kind_cash == 5)
					{
						popupOn = true;
						base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, -0.1f, -2f);
						base.transform.GetChild(0).GetChild(1).position = new Vector3(-0.6f, 0.3f, -3f);
						base.transform.GetChild(0).GetChild(0).forward = Vector3.forward;
					}
				}
			}
			GUI.Box(Crypto.Rect2(220f, 98f, 64f, 20f), Language.intxt[language, 233]);
			GUI.Box(Crypto.Rect2(296f, 98f, 64f, 20f), Language.intxt[language, 237]);
			GUI.Box(Crypto.Rect2(372f, 98f, 64f, 20f), Language.intxt[language, 370]);
			GUI.Box(Crypto.Rect2(220f, 188f, 64f, 20f), Language.intxt[language, 369]);
			GUI.Box(Crypto.Rect2(296f, 188f, 64f, 20f), Language.intxt[language, 199]);
			GUI.Box(Crypto.Rect2(372f, 188f, 64f, 20f), Language.intxt[language, 264]);
			if (GUI.Button(Crypto.Rect2(416f, 0f, 64f, 64f), string.Empty, bt_back))
			{
				Object.Destroy(base.gameObject);
				ui.SetActive(true);
				if (ui2 != null)
				{
					ui2.SetActive(true);
				}
				Time.timeScale = 1f;
			}
			if (GUI.Button(Crypto.Rect2(188f, 32f, 128f, 32f), Language.intxt[language, 358], bt_history))
			{
				linecount = 0;
				log_string = string.Empty;
				StreamReader streamReader = new StreamReader(Application.persistentDataPath + "/purchaselog.txt");
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					log_string = log_string + "\r\n" + text;
					linecount++;
				}
				kind_cash = 10;
			}
		}
		else
		{
			if (!popupOn && GUI.Button(Crypto.Rect2(416f, 0f, 64f, 64f), string.Empty, bt_back))
			{
				kind_cash = 0;
				base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, 2f, 2f);
				base.transform.GetChild(0).GetChild(1).position = new Vector3(0f, 2f, 2f);
			}
			if (kind_cash == 1)
			{
				GUI.DrawTexture(Crypto.Rect2(bg_posX_r, 200f, 480f, 120f), bg_black);
				if (freecash && GUI.Button(Crypto.Rect2(250f, 120f, 128f, 32f), Language.intxt[language, 371], bt_history))
				{
					kind_cash = 11;
				}
				for (int i = 0; i < 6; i++)
				{
					GUI.DrawTexture(Crypto.Rect2(i * 76 + 18, icon_posY, 64f, 84f), bg_item);
					if (GUI.Button(Crypto.Rect2(i * 76 + 18, icon_posY, 64f, 84f), string.Empty, bt_empty))
					{
						select_itemidx = i;
						if (!CmBillingAndroid.Instance.GetActivateFlag("itemindex[select_itemidx]"))
						{
							CmBillingAndroid.Instance.DoBilling(true, true, itemindex[select_itemidx], "CashShop(Clone)", "OnBillingResult");
						}
					}
					GUI.DrawTexture(Crypto.Rect2(i * 76 + 18, icon_posY, 64f, 64f), img_jade[i]);
					GUI.Label(Crypto.Rect2(i * 76 + 8, icon_posY + 62f, 64f, 20f), string.Empty + cost_jade[i], "txt12_w");
					GUI.DrawTexture(Crypto.Rect2(i * 76 + 62, icon_posY + 64f, 16f, 16f), icon_cashcost);
					GUI.DrawTexture(Crypto.Rect2(i * 76 + 18, icon_posY - 30f, 64f, 64f), txt_amount[i]);
				}
			}
			else if (kind_cash == 2)
			{
				GUI.DrawTexture(Crypto.Rect2(bg_posX_r, 200f, 480f, 120f), bg_black);
				for (int j = 0; j < 6; j++)
				{
					GUI.DrawTexture(Crypto.Rect2(j * 76 + 18, icon_posY, 64f, 84f), bg_item);
					if (GUI.Button(Crypto.Rect2(j * 76 + 18, icon_posY, 64f, 84f), string.Empty, bt_empty))
					{
						if (jade >= cost_coin[j])
						{
							select_itemidx = j;
							confirm = 2;
						}
						else
						{
							confirm = 3;
						}
					}
					GUI.DrawTexture(Crypto.Rect2(j * 76 + 18, icon_posY, 64f, 64f), img_coin[j]);
					GUI.DrawTexture(Crypto.Rect2(j * 76 + 20, icon_posY - 17f, 16f, 16f), icon_coin);
					GUI.DrawTexture(Crypto.Rect2(j * 76 + 21, icon_posY + 64f, 16f, 16f), icon_jade);
					GUI.Label(Crypto.Rect2(j * 76 + 26, icon_posY + 62f, 64f, 20f), string.Empty + cost_coin[j], "txt12_w");
					GUI.Label(Crypto.Rect2(j * 76 + 23, icon_posY - 20f, 64f, 20f), string.Empty + goods_coin[j], "txt12_w");
				}
			}
			else if (kind_cash == 11)
			{
				if (freecash && review > 0)
				{
					if (GUI.Button(Crypto.Rect2(200f, icon_posY - 70f, 256f, 64f), string.Empty, bt_empty))
					{
						Application.OpenURL(reviewURL);
						review = -1;
						Crypto.Save_int_key("n12", -1);
					}
					GUI.DrawTexture(Crypto.Rect2(200f, icon_posY - 70f, 256f, 64f), img_pr[1]);
					GUI.Label(Crypto.Rect2(200f, icon_posY - 70f, 256f, 64f), Language.intxt[language, 376], "txt12_0");
				}
			}
			else if (kind_cash == 4)
			{
				GUI.DrawTexture(Crypto.Rect2(bg_posX_r, 200f, 480f, 120f), bg_black);
				for (int k = 0; k < 10; k++)
				{
					if (unlock_weapon[k] == 0)
					{
						GUI.DrawTexture(Crypto.Rect2((float)(k * 76) + dragposX + 18f, icon_posY, 64f, 84f), bg_item);
						GUI.DrawTexture(Crypto.Rect2((float)(k * 76) + dragposX + 18f, icon_posY, 64f, 64f), img_weapon[k]);
						GUI.Box(Crypto.Rect2((float)(k * 76) + dragposX + 18f, icon_posY - 30f, 64f, 28f), script_name.txt_cos[language, 71 + k]);
						GUI.DrawTexture(Crypto.Rect2((float)(k * 76) + dragposX + 21f, icon_posY + 64f, 16f, 16f), icon_jade);
						GUI.Label(Crypto.Rect2((float)(k * 76) + dragposX + 26f, icon_posY + 62f, 64f, 20f), string.Empty + cost_weapon[k], "txt12_w");
					}
					else
					{
						GUI.DrawTexture(Crypto.Rect2((float)(k * 76) + dragposX + 18f, icon_posY, 64f, 84f), bg_item_0);
						GUI.DrawTexture(Crypto.Rect2((float)(k * 76) + dragposX + 18f, icon_posY, 64f, 64f), img_weapon[k]);
						GUI.DrawTexture(Crypto.Rect2((float)(k * 76) + dragposX + 18f, icon_posY, 64f, 64f), soldout);
					}
					if (GUI.Button(Crypto.Rect2((float)(k * 76) + dragposX + 18f, icon_posY, 64f, 84f), string.Empty, bt_empty) && !scrollOn)
					{
						popupOn = true;
						base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, -0.1f, -2f);
						base.transform.GetChild(0).GetChild(1).position = new Vector3(-0.6f, 0.3f, -3f);
						selectweapon = k;
						SetUpWeapon(weapon_seed[selectweapon + 6]);
						script_weapon.SetWeapon(selweapon_meshkind, selweapon_kind);
						for (int l = 0; l < spine_dummy.GetChildCount(); l++)
						{
							spine_dummy.GetChild(l).gameObject.layer = 2;
						}
					}
					if (k == cur_weapon - 6)
					{
						GUI.Box(Crypto.Rect2((float)(k * 76) + dragposX + 18f, icon_posY - 30f, 64f, 20f), Language.intxt[language, 89]);
					}
				}
				if (popupOn)
				{
					GUI.Label(Crypto.Rect2(266f, 46f, 128f, 14f), script_name.txt_cos[language, selweapon_name], "txt12_w");
					GUI.DrawTexture(Crypto.Rect2(410f, 40f, 26f, 26f), weapon_kindicon[selweapon_kind]);
					for (int m = 0; m < 3; m++)
					{
						GUI.DrawTexture(Crypto.Rect2(302f, 76 + m * 20, 140f, 16f), titlebase_w);
					}
					if (selectweapon < 0)
					{
						GUI.Label(Crypto.Rect2(306f, 116f, 128f, 16f), script_name.txt_cos[language, selweapon_special_txt], "txt12_b");
					}
					else
					{
						GUI.DrawTexture(Crypto.Rect2(302f, 136f, 140f, 16f), titlebase_w);
						GUI.Label(Crypto.Rect2(306f, 116f, 128f, 16f), script_name.txt_cos[language, 120], "txt12_b");
						GUI.Label(Crypto.Rect2(306f, 136f, 128f, 16f), script_name.txt_cos[language, selweapon_special_txt], "txt12_b");
					}
					GUI.Label(Crypto.Rect2(300f, 76f, 128f, 16f), Language.intxt[language, 141] + "   " + selweapon_minatk + " - " + selweapon_maxatk, "txt12_0");
					GUI.Label(Crypto.Rect2(306f, 96f, 128f, 16f), Language.intxt[language, 153] + "   " + (selweapon_spd * 100f).ToString("F1"), "txt12_0");
					if (selectweapon >= 0)
					{
						if (unlock_weapon[selectweapon] == 0)
						{
							if (GUI.Button(Crypto.Rect2(308f, 156f, 64f, 32f), Language.intxt[language, 6], bt_yesno))
							{
								select_itemidx = selectweapon;
								confirm = 5;
							}
						}
						else if (cur_weapon != selectweapon + 6)
						{
							if (scene_kind > 0)
							{
								return;
							}
							if (GUI.Button(Crypto.Rect2(308f, 156f, 64f, 32f), Language.intxt[language, 10], bt_yesno))
							{
								cur_weapon = selectweapon + 6;
								Crypto.Save_int_key("n44", selectweapon + 6);
								Crypto.Save_int_key("n34", selweapon_meshkind + selweapon_kind * 100);
								Crypto.Save_int_key("n31", selweapon_maxatk);
								Crypto.Save_int_key("n04", selweapon_minatk);
								Crypto.Save_int_key("n35", (int)(selweapon_spd * 100f));
								Crypto.Save_int_key("n38", selweapon_grade * 10 + selweapon_special);
							}
						}
					}
					if (GUI.Button(Crypto.Rect2(378f, 156f, 64f, 32f), Language.intxt[language, 3], bt_yesno))
					{
						popupOn = false;
						base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, 2f, 2f);
						base.transform.GetChild(0).GetChild(1).position = new Vector3(0f, 2f, 2f);
					}
				}
			}
			else if (kind_cash == 5)
			{
				GUI.DrawTexture(Crypto.Rect2(bg_posX_r, 200f, 480f, 120f), bg_black);
				for (int n = 0; n < 10; n++)
				{
					if (unlock_costume[n] == 0)
					{
						GUI.DrawTexture(Crypto.Rect2((float)(n * 76) + dragposX + 18f, icon_posY, 64f, 84f), bg_item);
						GUI.DrawTexture(Crypto.Rect2((float)(n * 76) + dragposX + 18f, icon_posY, 64f, 64f), img_armor[n]);
						GUI.Box(Crypto.Rect2((float)(n * 76) + dragposX + 18f, icon_posY - 30f, 64f, 28f), script_name.txt_cos[language, 8 + n]);
						GUI.DrawTexture(Crypto.Rect2((float)(n * 76) + dragposX + 21f, icon_posY + 64f, 16f, 16f), icon_jade);
						GUI.Label(Crypto.Rect2((float)(n * 76) + dragposX + 26f, icon_posY + 62f, 64f, 20f), string.Empty + cost_armor[n], "txt12_w");
					}
					else
					{
						GUI.DrawTexture(Crypto.Rect2((float)(n * 76) + dragposX + 18f, icon_posY, 64f, 84f), bg_item_0);
						GUI.DrawTexture(Crypto.Rect2((float)(n * 76) + dragposX + 18f, icon_posY, 64f, 64f), img_armor[n]);
						GUI.DrawTexture(Crypto.Rect2((float)(n * 76) + dragposX + 18f, icon_posY, 64f, 64f), soldout);
					}
					if (GUI.Button(Crypto.Rect2((float)(n * 76) + dragposX + 18f, icon_posY, 64f, 84f), string.Empty, bt_empty) && !scrollOn)
					{
						popupOn = true;
						base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, -0.1f, -2f);
						base.transform.GetChild(0).GetChild(1).position = new Vector3(-0.6f, 0.3f, -3f);
						selectequip = n;
						SetUpArmor(costume_seed[selectequip + 6]);
						script_costume.Costume(selequip_index);
					}
					if (n == cur_equip - 6)
					{
						GUI.Box(Crypto.Rect2((float)(n * 76) + dragposX + 18f, icon_posY - 30f, 64f, 20f), Language.intxt[language, 89]);
					}
				}
				if (popupOn)
				{
					for (int num2 = 0; num2 < 2; num2++)
					{
						GUI.DrawTexture(Crypto.Rect2(302f, 80 + num2 * 20, 140f, 16f), titlebase_w);
					}
					GUI.Label(Crypto.Rect2(266f, 46f, 128f, 16f), script_name.txt_cos[language, selequip_index + 1], "txt12_w");
					GUI.Label(Crypto.Rect2(292f, 80f, 150f, 16f), Language.intxt[language, 142] + " + " + selequip_hp, "txt12_0");
					if (selectequip < 0)
					{
						GUI.Label(Crypto.Rect2(292f, 100f, 150f, 16f), string.Empty + script_name.txt_cos[language, selequip_special + 21], "txt12_b");
					}
					else
					{
						GUI.DrawTexture(Crypto.Rect2(302f, 120f, 140f, 16f), titlebase_w);
						GUI.Label(Crypto.Rect2(292f, 100f, 150f, 16f), string.Empty + script_name.txt_cos[language, 35], "txt12_b");
						GUI.Label(Crypto.Rect2(292f, 120f, 150f, 16f), string.Empty + script_name.txt_cos[language, selequip_special + 21], "txt12_b");
					}
					if (selectequip >= 0)
					{
						if (unlock_costume[selectequip] == 0)
						{
							if (GUI.Button(Crypto.Rect2(308f, 156f, 64f, 32f), Language.intxt[language, 6], bt_yesno))
							{
								select_itemidx = selectweapon;
								confirm = 8;
							}
						}
						else if (cur_equip != selectequip + 6)
						{
							if (scene_kind > 0)
							{
								return;
							}
							if (GUI.Button(Crypto.Rect2(308f, 156f, 64f, 32f), Language.intxt[language, 10], bt_yesno))
							{
								cur_equip = selectequip + 6;
								Crypto.Save_int_key("n05", selectequip + 6);
								Crypto.Save_int_key("n43", selequip_index);
							}
						}
					}
					if (GUI.Button(Crypto.Rect2(378f, 156f, 64f, 32f), Language.intxt[language, 3], bt_yesno))
					{
						popupOn = false;
						base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, 2f, 2f);
						base.transform.GetChild(0).GetChild(1).position = new Vector3(0f, 2f, 2f);
					}
				}
			}
			else if (kind_cash == 6)
			{
				GUI.DrawTexture(Crypto.Rect2(bg_posX_r, 200f, 480f, 120f), bg_black);
				for (int num3 = 0; num3 < 6; num3++)
				{
					if (accessory[num3] > 0)
					{
						GUI.DrawTexture(Crypto.Rect2(num3 * 76 + 18, icon_posY, 64f, 84f), bg_item_0);
						GUI.DrawTexture(Crypto.Rect2(num3 * 76 + 18, icon_posY, 64f, 64f), img_acce[num3]);
						GUI.DrawTexture(Crypto.Rect2(num3 * 76 + 18, icon_posY, 64f, 64f), soldout);
					}
					else
					{
						GUI.DrawTexture(Crypto.Rect2(num3 * 76 + 18, icon_posY, 64f, 84f), bg_item);
						GUI.DrawTexture(Crypto.Rect2(num3 * 76 + 18, icon_posY, 64f, 64f), img_acce[num3]);
						if (GUI.Button(Crypto.Rect2(num3 * 76 + 18, icon_posY, 64f, 84f), string.Empty, bt_empty))
						{
							select_itemidx = num3;
							confirm = 4;
						}
						GUI.DrawTexture(Crypto.Rect2(num3 * 76 + 21, icon_posY + 64f, 16f, 16f), icon_jade);
						GUI.Label(Crypto.Rect2(num3 * 76 + 26, icon_posY + 62f, 64f, 20f), string.Empty + cost_acce[num3], "txt12_w");
					}
					GUI.Box(Crypto.Rect2(num3 * 76 + 18, icon_posY - 30f, 64f, 28f), string.Empty + Language.intxt[language, 331 + num3]);
				}
			}
			else if (kind_cash == 3)
			{
				GUI.DrawTexture(Crypto.Rect2(bg_posX_r, 200f, 480f, 120f), bg_black);
				for (int num4 = 0; num4 < 6; num4++)
				{
					GUI.DrawTexture(Crypto.Rect2(num4 * 76 + 18, icon_posY, 64f, 84f), bg_item);
					if (img_etc[num4] != null)
					{
						GUI.DrawTexture(Crypto.Rect2(num4 * 76 + 18, icon_posY, 64f, 64f), img_etc[num4]);
						if (GUI.Button(Crypto.Rect2(num4 * 76 + 18, icon_posY, 64f, 84f), string.Empty, bt_empty))
						{
							select_itemidx = num4;
							if (select_itemidx == 0)
							{
								confirm = 6;
							}
							else
							{
								confirm = 7;
							}
						}
						GUI.DrawTexture(Crypto.Rect2(num4 * 76 + 21, icon_posY + 64f, 16f, 16f), icon_jade);
						GUI.Label(Crypto.Rect2(num4 * 76 + 26, icon_posY + 62f, 64f, 20f), string.Empty + cost_etc[num4], "txt12_w");
					}
					else
					{
						GUI.DrawTexture(Crypto.Rect2(num4 * 76 + 18, icon_posY, 64f, 84f), bg_item_0);
					}
				}
				GUI.Box(Crypto.Rect2(18f, icon_posY - 30f, 64f, 28f), string.Empty + Language.intxt[language, 253]);
				GUI.Box(Crypto.Rect2(94f, icon_posY - 30f, 64f, 28f), Language.intxt[language, 255] + "\r\nx 1");
				GUI.Box(Crypto.Rect2(170f, icon_posY - 30f, 64f, 28f), Language.intxt[language, 255] + "\r\nx 5");
				GUI.Box(Crypto.Rect2(246f, icon_posY - 30f, 64f, 28f), Language.intxt[language, 255] + "\r\nx 10");
			}
			else if (kind_cash == 10)
			{
				GUI.DrawTexture(Crypto.Rect2(210f, 60f, 256f, 256f), bg_cashlist);
				if (Input.GetMouseButtonDown(0))
				{
					startMousePosY = Input.mousePosition.y;
					prev_scrollPosition = scrollPosition;
				}
				if (Input.GetMouseButton(0) && Crypto.Rect2(230f, 70f, 220f, 224f).Contains(Event.current.mousePosition))
				{
					curMousePosY = Input.mousePosition.y;
					scrollPosition = prev_scrollPosition + Vector2.up * (curMousePosY - startMousePosY) * (320f / (float)Screen.height);
				}
				scrollPosition = GUI.BeginScrollView(Crypto.Rect2(230f, 70f, 240f, 224f), scrollPosition, Crypto.Rect2(0f, 0f, 220f, linecount * 14 + 10));
				if (linecount == 0)
				{
					GUI.Label(Crypto.Rect2(0f, 0f, 220f, 64f), Language.intxt[language, 159], "txt12_0");
				}
				else
				{
					GUI.Label(Crypto.Rect2(0f, 0f, 220f, linecount * 14 + 10), log_string);
				}
				GUI.EndScrollView();
			}
		}
		GUI.enabled = true;
		if (confirm == 2)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 90f, 256f, 128f), pop_blank2);
			GUI.Box(Crypto.Rect2(176f, 96f, 128f, 20f), Language.intxt[language, 237] + "  " + goods_coin[select_itemidx]);
			GUI.DrawTexture(Crypto.Rect2(204f, 120f, 16f, 16f), icon_jade);
			GUI.Label(Crypto.Rect2(208f, 120f, 64f, 16f), string.Empty + cost_coin[select_itemidx], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 140f, 230f, 16f), Language.intxt[language, 350], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 160f, 230f, 16f), Language.intxt[language, 310], "txt12_0");
			if (GUI.Button(Crypto.Rect2(170f, 180f, 64f, 32f), Language.intxt[language, 1], bt_yesno))
			{
				if (Crypto.Property_change(-cost_coin[select_itemidx], true))
				{
					jade -= cost_coin[select_itemidx];
					coin += goods_coin[select_itemidx];
					Crypto.Property_change(goods_coin[select_itemidx], false);
					PurchaseLog.LogOn(Language.intxt[language, 234] + " (" + cost_coin[select_itemidx] + ")\t" + Language.intxt[language, 237]);
				}
				confirm = 0;
			}
			else if (GUI.Button(Crypto.Rect2(240f, 180f, 64f, 32f), Language.intxt[language, 2], bt_yesno))
			{
				confirm = 0;
			}
		}
		else if (confirm == 3)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 90f, 256f, 128f), pop_blank2);
			GUI.Label(Crypto.Rect2(120f, 130f, 230f, 16f), Language.intxt[language, 21], "txt12_0");
			if (GUI.Button(Crypto.Rect2(170f, 180f, 64f, 32f), Language.intxt[language, 1], bt_yesno))
			{
				starttime = Time.realtimeSinceStartup;
				popupOn = false;
				base.transform.GetChild(0).GetChild(0).position = new Vector3(0f, 2f, 2f);
				base.transform.GetChild(0).GetChild(1).position = new Vector3(0f, 2f, 2f);
				kind_cash = 1;
				confirm = 0;
			}
			else if (GUI.Button(Crypto.Rect2(240f, 180f, 64f, 32f), Language.intxt[language, 2], bt_yesno))
			{
				confirm = 0;
			}
		}
		else if (confirm == 4)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 90f, 256f, 128f), pop_blank2);
			GUI.Box(Crypto.Rect2(176f, 96f, 128f, 20f), Language.intxt[language, 331 + select_itemidx]);
			GUI.Label(Crypto.Rect2(120f, 122f, 230f, 16f), Language.intxt[language, 351 + select_itemidx], "txt12_0");
			GUI.DrawTexture(Crypto.Rect2(164f, 144f, 16f, 16f), icon_jade);
			GUI.Label(Crypto.Rect2(120f, 144f, 230f, 16f), string.Empty + cost_acce[select_itemidx] + "   " + Language.intxt[language, 350], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 162f, 230f, 16f), Language.intxt[language, 310], "txt12_0");
			if (GUI.Button(Crypto.Rect2(170f, 180f, 64f, 32f), Language.intxt[language, 1], bt_yesno))
			{
				if (jade >= cost_acce[select_itemidx])
				{
					if (Crypto.Property_change(-cost_acce[select_itemidx], true))
					{
						accessory[select_itemidx] = 1;
						jade -= cost_acce[select_itemidx];
						PlayerPrefsX.SetIntArray("n36", accessory);
						confirm = 0;
						PurchaseLog.LogOn(Language.intxt[language, 234] + " (" + cost_acce[select_itemidx] + ")\t" + Language.intxt[language, 331 + select_itemidx]);
					}
				}
				else
				{
					confirm = 3;
				}
			}
			else if (GUI.Button(Crypto.Rect2(240f, 180f, 64f, 32f), Language.intxt[language, 2], bt_yesno))
			{
				confirm = 0;
			}
		}
		else if (confirm == 5)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 90f, 256f, 128f), pop_blank2);
			GUI.Box(Crypto.Rect2(176f, 96f, 128f, 20f), script_name.txt_cos[language, selweapon_name]);
			GUI.DrawTexture(Crypto.Rect2(200f, 124f, 16f, 16f), icon_jade);
			GUI.Label(Crypto.Rect2(120f, 124f, 230f, 16f), string.Empty + cost_weapon[select_itemidx], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 144f, 230f, 16f), string.Empty + Language.intxt[language, 350], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 162f, 230f, 16f), Language.intxt[language, 310], "txt12_0");
			if (GUI.Button(Crypto.Rect2(170f, 180f, 64f, 32f), Language.intxt[language, 1], bt_yesno))
			{
				if (jade >= cost_weapon[selectweapon])
				{
					if (Crypto.Property_change(-cost_weapon[selectweapon], true))
					{
						jade -= cost_weapon[selectweapon];
						unlock_weapon[selectweapon] = 1;
						PlayerPrefsX.SetIntArray("n40", unlock_weapon);
						confirm = 0;
						PurchaseLog.LogOn(Language.intxt[language, 234] + " (" + cost_weapon[selectweapon] + ")\t" + script_name.txt_cos[language, selweapon_name]);
					}
				}
				else
				{
					confirm = 3;
				}
			}
			else if (GUI.Button(Crypto.Rect2(240f, 180f, 64f, 32f), Language.intxt[language, 2], bt_yesno))
			{
				confirm = 0;
			}
		}
		else if (confirm == 6)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 90f, 256f, 128f), pop_blank2);
			if (select_itemidx == 0)
			{
				GUI.Box(Crypto.Rect2(160f, 96f, 160f, 22f), Language.intxt[language, 253] + " (???) x 1");
			}
			GUI.DrawTexture(Crypto.Rect2(204f, 120f, 16f, 16f), icon_jade);
			GUI.Label(Crypto.Rect2(208f, 120f, 64f, 16f), string.Empty + cost_etc[select_itemidx], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 140f, 230f, 16f), Language.intxt[language, 350], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 162f, 230f, 16f), Language.intxt[language, 310], "txt12_0");
			if (GUI.Button(Crypto.Rect2(170f, 180f, 64f, 32f), Language.intxt[language, 1], bt_yesno))
			{
				if (jade >= cost_etc[select_itemidx])
				{
					if (Crypto.Property_change(-cost_etc[select_itemidx], true))
					{
						gem_inven = PlayerPrefsX.GetIntArray("n39");
						if (select_itemidx == 0)
						{
							int num5 = Random.Range(0, 100);
							int num6 = 0;
							num6 = ((num5 > 96) ? 4 : ((num5 > 88) ? 3 : ((num5 > 68) ? 2 : ((num5 > 40) ? 1 : 0))));
							gem_inven[num6]++;
							icon_gem = Resources.Load("jewel0" + (num6 + 1) + "a") as Texture2D;
							confirm = 9;
						}
						else if (select_itemidx == 1)
						{
							gem_inven[4]++;
							confirm = 0;
						}
						else
						{
							gem_inven[4] += 5;
							confirm = 0;
						}
						PlayerPrefsX.SetIntArray("n39", gem_inven);
						jade -= cost_etc[select_itemidx];
						PurchaseLog.LogOn(Language.intxt[language, 234] + " (" + cost_etc[select_itemidx] + ")\t" + Language.intxt[language, 253]);
					}
				}
				else
				{
					confirm = 3;
				}
			}
			else if (GUI.Button(Crypto.Rect2(240f, 180f, 64f, 32f), Language.intxt[language, 2], bt_yesno))
			{
				confirm = 0;
			}
		}
		else if (confirm == 7)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 90f, 256f, 128f), pop_blank2);
			if (select_itemidx == 1)
			{
				GUI.Box(Crypto.Rect2(160f, 96f, 160f, 22f), Language.intxt[language, 255] + " x 1");
			}
			else if (select_itemidx == 2)
			{
				GUI.Box(Crypto.Rect2(160f, 96f, 160f, 22f), Language.intxt[language, 255] + " x 5");
			}
			else
			{
				GUI.Box(Crypto.Rect2(160f, 96f, 160f, 22f), Language.intxt[language, 255] + " x 10");
			}
			GUI.DrawTexture(Crypto.Rect2(204f, 120f, 16f, 16f), icon_jade);
			GUI.Label(Crypto.Rect2(208f, 120f, 64f, 16f), string.Empty + cost_etc[select_itemidx], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 140f, 230f, 16f), Language.intxt[language, 350], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 162f, 230f, 16f), Language.intxt[language, 310], "txt12_0");
			if (GUI.Button(Crypto.Rect2(170f, 180f, 64f, 32f), Language.intxt[language, 1], bt_yesno))
			{
				if (jade >= cost_etc[select_itemidx])
				{
					if (Crypto.Property_change(-cost_etc[select_itemidx], true))
					{
						int num7 = Crypto.Load_int_key("n10");
						num7 = ((select_itemidx == 1) ? (num7 + 1) : ((select_itemidx != 2) ? (num7 + 10) : (num7 + 5)));
						Crypto.Save_int_key("n10", num7);
						jade -= cost_etc[select_itemidx];
						PurchaseLog.LogOn(Language.intxt[language, 234] + " (" + cost_etc[select_itemidx] + ")\t" + Language.intxt[language, 255]);
					}
					confirm = 0;
				}
				else
				{
					confirm = 3;
				}
			}
			else if (GUI.Button(Crypto.Rect2(240f, 180f, 64f, 32f), Language.intxt[language, 2], bt_yesno))
			{
				confirm = 0;
			}
		}
		else if (confirm == 8)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 90f, 256f, 128f), pop_blank2);
			GUI.Box(Crypto.Rect2(176f, 96f, 128f, 20f), script_name.txt_cos[language, selectequip + 8]);
			GUI.DrawTexture(Crypto.Rect2(200f, 124f, 16f, 16f), icon_jade);
			GUI.Label(Crypto.Rect2(120f, 124f, 230f, 16f), string.Empty + cost_armor[selectequip], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 144f, 230f, 16f), string.Empty + Language.intxt[language, 350], "txt12_b");
			GUI.Label(Crypto.Rect2(120f, 162f, 230f, 16f), Language.intxt[language, 310], "txt12_0");
			if (GUI.Button(Crypto.Rect2(170f, 180f, 64f, 32f), Language.intxt[language, 1], bt_yesno))
			{
				if (jade >= cost_armor[selectequip])
				{
					if (Crypto.Property_change(-cost_armor[selectequip], true))
					{
						jade -= cost_armor[selectequip];
						unlock_costume[selectequip] = 1;
						PlayerPrefsX.SetIntArray("n18", unlock_costume);
						PurchaseLog.LogOn(Language.intxt[language, 234] + " (" + cost_armor[selectequip] + ")\t" + script_name.txt_cos[language, selectequip + 8]);
					}
					confirm = 0;
				}
				else
				{
					confirm = 3;
				}
			}
			else if (GUI.Button(Crypto.Rect2(240f, 180f, 64f, 32f), Language.intxt[language, 2], bt_yesno))
			{
				confirm = 0;
			}
		}
		else if (confirm == 9)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 90f, 256f, 128f), pop_blank2);
			GUI.Label(Crypto.Rect2(120f, 110f, 230f, 16f), Language.intxt[language, 375], "txt12_0");
			if (icon_gem != null)
			{
				GUI.DrawTexture(Crypto.Rect2(224f, 130f, 32f, 32f), icon_gem);
			}
			if (GUI.Button(Crypto.Rect2(208f, 180f, 64f, 32f), Language.intxt[language, 0], bt_yesno))
			{
				confirm = 0;
			}
		}
	}
}
