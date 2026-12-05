using System;
using System.Collections;
using UnityEngine;

public class UI_Ingame : MonoBehaviour
{
	private int chamaxhp = 100;

	private int chahp = 100;

	private float chasp = 100f;

	private float chamaxsp = 100f;

	private float chaexp;

	private int chalv = 1;

	private int atk;

	private int def;

	private int hit;

	private int spr;

	private bool chargeon;

	private bool infinitymode;

	private bool returnmap;

	private int soul = 1;

	private float f_soul;

	private int jade;

	private int coin;

	private int dropcoin;

	private int dropjade;

	private float soulgain;

	public Transform pack;

	public Transform pt_levelup;

	public Transform num_level;

	public Transform ui_ingame_gui;

	private Transform txt_result;

	private Transform g_mp;

	private Transform g_hp;

	private Transform g_power;

	private TextMesh stage_num;

	private Transform getcoin_num;

	private int chaprevlv;

	private int damagecount;

	private float finishdelay;

	private float hp_length;

	private float sp_length;

	private float mp_length;

	private float exp_height;

	private float playtime;

	private bool general;

	private bool generaldead;

	private bool gauge_scalechange;

	private int cur_general = -1;

	public int cur_difficulty;

	private int play_kind;

	private float f_charge;

	private bool loadingfinish;

	private int enemykill;

	private int grappling;

	private int finalstage;

	private int exattack;

	private int max_stage_index;

	private int cur_stage_index;

	private int tutorial = -1;

	private int getcoin;

	private short killcount;

	private short rewardkind;

	private int totalkillcount;

	private short stage_progress;

	private Cha_Control script_cha;

	private MakeUI script_pack;

	private Spawn script_spawn;

	private UI_Ingame_GUI script_OnGUI;

	private Icon_Skill script_icon;

	private Gauge_UV gauge_hp;

	private Gauge_UV gauge_sp;

	private Gauge_UV gauge_mp;

	private Gauge_UV gauge_exp;

	private Gauge_UV gauge_power;

	private Gauge_UV gauge_stage;

	private void OnApplicationPause()
	{
		if (script_OnGUI != null && !ui_ingame_gui.gameObject.activeSelf)
		{
			PauseOn();
		}
	}

	private void Start()
	{
		tutorial = Crypto.Load_int_key("tutorial");
		max_stage_index = Crypto.Load_int_key("n06");
		chalv = Crypto.Load_int_key("n47");
		chaprevlv = chalv;
		chaexp = Crypto.Load_int_key("n11");
		script_OnGUI = ui_ingame_gui.GetComponent<UI_Ingame_GUI>();
		script_cha = GameObject.FindWithTag("Player").GetComponent<Cha_Control>();
		script_icon = GameObject.FindWithTag("icon_skill").GetComponent<Icon_Skill>();
		script_spawn = GameObject.FindWithTag("Respawn").GetComponent<Spawn>();
		script_pack = pack.GetComponent<MakeUI>();
		infinitymode = script_spawn.infinitymode;
		finalstage = script_spawn.finalstage;
		soulgain = (float)chalv * 0.003f + 0.05f;
		play_kind = Crypto.Load_int_key("play_kind");
		cur_difficulty = Crypto.Load_int_key("n14");
		if (infinitymode)
		{
			GameObject gameObject = Resources.Load("stagenum_cave") as GameObject;
			Transform transform = (Transform)UnityEngine.Object.Instantiate(gameObject.transform, gameObject.transform.localPosition, Quaternion.identity);
			stage_num = transform.GetComponent<TextMesh>();
			GameObject gameObject2 = Resources.Load("getcoin_num") as GameObject;
			getcoin_num = (Transform)UnityEngine.Object.Instantiate(gameObject2.transform, gameObject2.transform.localPosition, Quaternion.identity);
			cur_difficulty = 0;
		}
		else if (cur_difficulty == 1)
		{
			if (play_kind == 5)
			{
				playtime = 300f;
			}
			else if (play_kind == 6)
			{
				playtime = 240f;
			}
			else if (play_kind == 7)
			{
				playtime = 240f;
			}
			else
			{
				playtime = 240f;
			}
			script_pack.CreatCustomPlane(Vector2.one * 0.15f, 0f, new Vector3(0.2f, 2.9f, 2.1f), new Vector2(0.375f, 0.625f), new Vector2(0.4375f, 0.6875f), "icon_clock", null, 0f, 0);
			GameObject gameObject3 = Resources.Load("stagenum_cave") as GameObject;
			Transform transform2 = (Transform)UnityEngine.Object.Instantiate(gameObject3.transform, gameObject3.transform.localPosition, Quaternion.identity);
			transform2.position -= new Vector3(0.04f, 0.02f, 0f);
			stage_num = transform2.GetComponent<TextMesh>();
			stage_num.characterSize = 0.03f;
			InvokeRepeating("CountDown", 0.1f, 1f);
		}
		jade = Crypto.Load_int_key("n24");
		coin = Crypto.Load_int_key("n17");
		f_soul = soul;
		cur_general = script_spawn.cur_general;
		chamaxsp = script_cha.maxsp;
		script_pack.CreatCustomPlane(new Vector2(0.25f, 0.25f), 0f, new Vector3(-1.35f, 2.85f, 2f), new Vector2(0.5f, 0.625f), new Vector2(0.625f, 0.75f), "bg_hp", null, 0f, 0);
		if (cur_difficulty != 2)
		{
			g_hp = script_pack.CreatCustomPlane(new Vector2(0.9f, 0.1f), 0f, new Vector3(-0.757f, 2.92f, 1.8f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5625f), "gauge_hp", "Gauge_UV", 0.2f, 0);
		}
		else
		{
			g_hp = script_pack.CreatCustomPlane(new Vector2(0.4f, 0.12f), 0f, new Vector3(-0.9f, 2.94f, 1.8f), new Vector2(0f, 0.625f), new Vector2(0.1875f, 0.6875f), "gauge_hp", "Gauge_UV", 0f, 0);
		}
		g_power = script_pack.CreatCustomPlane(new Vector2(0.4f, 0.05f), 0f, new Vector3(0f, 2.4f, 2.1f), new Vector2(0.5f, 0.5f), new Vector2(1f, 0.5625f), "gauge_power", "Gauge_UV", 0f, 0);
		g_mp = script_pack.CreatCustomPlane(new Vector2(1.06f, 0.1f), 0f, new Vector3(-0.6775f, 2.78f, 1.8f), new Vector2(0f, 0.588f), new Vector2(0.5f, 0.625f), "gauge_mp", "Gauge_UV", 0f, 0);
		Transform transform3 = script_pack.CreatCustomPlane(new Vector2(1.06f, 0.05f), 0f, new Vector3(-0.6775f, 2.85f, 1.8f), new Vector2(0f, 0.47f), new Vector2(0.5f, 0.498f), "gauge_sp", "Gauge_UV", 0.12f, 0);
		Transform transform4 = script_pack.CreatCustomPlane(Vector2.one * 0.186f, 0f, new Vector3(-1.352f, 2.85f, 2.1f), new Vector2(0.875f, 0.75f), new Vector2(1f, 0.875f), "gauge_exp", "Gauge_UV", 0f, 0);
		if (play_kind <= 5)
		{
			script_pack.CreatCustomPlane(new Vector2(0.24f, 0.08f), 0f, new Vector3(0.63f, 2.91f, 2.1f), new Vector2(0.8125f, 0.6875f), new Vector2(1f, 0.75f), "stage", null, 0f, 0);
			Transform transform5 = script_pack.CreatCustomPlane(new Vector2(0.5f, 0.12f), 0f, new Vector3(1f, 2.91f, 2.1f), new Vector2(0.25f, 0.6875f), new Vector2(0.5f, 0.75f), "cur_stage", "Gauge_UV", 0f, 0);
			gauge_stage = transform5.GetComponent<Gauge_UV>();
		}
		gauge_hp = g_hp.GetComponent<Gauge_UV>();
		gauge_mp = g_mp.GetComponent<Gauge_UV>();
		gauge_sp = transform3.GetComponent<Gauge_UV>();
		gauge_exp = transform4.GetComponent<Gauge_UV>();
		gauge_power = g_power.GetComponent<Gauge_UV>();
		g_mp.localScale = Vector3.zero;
		script_icon.SoulMeasure(soul);
		GameObject gameObject4 = GameObject.Find("Loading_f");
		if (gameObject4 == null)
		{
			LoadingFinish();
			Camera.main.transform.GetChild(0).gameObject.SetActive(true);
		}
		g_power.gameObject.SetActive(false);
	}

	private void CountDown()
	{
		int num = (int)(playtime / 60f);
		int num2 = (int)playtime % 60;
		string text = " : ";
		if (num2 < 10)
		{
			text = " : 0";
		}
		stage_num.text = num + text + num2;
	}

	public void SoulStartplus()
	{
		soul = 5;
	}

	public bool CallGeneral(short _dead)
	{
		if (cur_general < 0)
		{
			return false;
		}
		if (!script_cha.life || generaldead)
		{
			return false;
		}
		if (chasp >= 10f)
		{
			if (!general)
			{
				general = true;
				script_icon.SkillIcon_Move(true);
				script_icon.PetIcon_Move(true);
				script_icon.GeneralSkillFillbox(true);
			}
			else
			{
				general = false;
				script_icon.SkillIcon_Move(false);
				script_icon.PetIcon_Move(false);
				script_icon.GeneralSkillFillbox(false);
			}
			g_hp.localScale = -Vector3.one;
			gauge_scalechange = true;
			script_spawn.CallGeneral(general, chahp, chamaxhp);
			script_cha.GeneralOnOff(general, _dead);
			return true;
		}
		return false;
	}

	public void GeneralDead()
	{
		general = false;
		generaldead = true;
		script_icon.SkillIcon_Move(false);
		script_icon.PetIcon_Move(false);
		script_icon.GeneralSkillFillbox(false);
		script_icon.GeneralDead();
	}

	public void WaveSet(int _count)
	{
		enemykill = script_spawn.enemykill;
		grappling = script_spawn.grappling;
		exattack = script_cha.exattack;
		Crypto.Save_int_key("enemykill", enemykill);
		Crypto.Save_int_key("grappling", grappling);
		Crypto.Save_int_key("exattack", exattack);
		Crypto.Save_int_key("dropjade", dropjade);
		Crypto.Save_int_key("dropcoin", dropcoin);
		Crypto.Save_int_key("n47", chalv);
		Crypto.Save_int_key("n11", (int)chaexp);
		if (infinitymode)
		{
			Crypto.Save_int_key("score_cave", totalkillcount);
			stage_progress = 0;
			killcount = 0;
			gauge_stage.UvMove(Vector2.zero);
			stage_num.text = (_count + 1).ToString();
			if (_count % 3 == 0)
			{
				getcoin += cur_stage_index * 20 + 280;
				Crypto.Property_change(getcoin, false);
				getcoin_num.GetComponent<CaveGetCoinNum>().GetOn(getcoin);
			}
			ShowTxt(0);
		}
		script_icon.SaveSkillUse();
		script_spawn.GeneralHP();
		if (_count == -1)
		{
			if (infinitymode)
			{
				Crypto.Save_int_key("stage_clear", -1000);
			}
			else
			{
				Crypto.Save_int_key("stage_clear", 0);
			}
			Stagefinish();
			ShowTxt(-1);
		}
		else if (_count >= finalstage)
		{
			cur_stage_index = Crypto.Load_int_key("cur_stage_index");
			rewardkind = script_spawn.rewardkind;
			if (cur_stage_index == max_stage_index)
			{
				Crypto.Save_int_key("storycutin", 1);
				if (max_stage_index < 6)
				{
					Crypto.Save_int_key("tutorial", max_stage_index + 1);
					if (max_stage_index == 4)
					{
						Crypto.Save_int_key("n37", 2);
					}
				}
			}
			short num = 1;
			if (cur_difficulty == 2)
			{
				num += 100;
			}
			else if (cur_difficulty == 1)
			{
				num += 10;
			}
			if (infinitymode)
			{
				Crypto.Save_int_key("stage_clear", -1000);
			}
			else
			{
				Crypto.Save_int_key("stage_clear", rewardkind * 1000 + num);
			}
			Stagefinish();
			ShowTxt(1);
			if (max_stage_index > 4)
			{
				int num2 = UnityEngine.Random.Range(0, 100);
				if (num2 < 20)
				{
					Crypto.Save_int_key("n37", UnityEngine.Random.Range(0, max_stage_index - 1));
				}
			}
		}
		else
		{
			StartCoroutine(WaveClear());
		}
	}

	public void ShowTxt(int isSuccess)
	{
		Vector2 startUV = Vector2.up * 0.5f + Vector2.up * ((float)isSuccess * 0.25f);
		if (txt_result == null)
		{
			txt_result = script_pack.Creat_result(new Vector2(1.6f, 0.4f), new Vector3(0f, 2.2f, 2f), "txt_result");
		}
		else
		{
			txt_result.gameObject.SetActive(true);
		}
		txt_result.GetComponent<Txt_result>().UvMove(startUV);
	}

	public void Stagefinish()
	{
		returnmap = true;
	}

	public IEnumerator WaveClear()
	{
		yield return new WaitForSeconds(2f);
		script_spawn.RegenStart();
		script_cha.Spcharge(100f);
		if (tutorial == -10)
		{
			ui_ingame_gui.gameObject.SetActive(true);
			script_OnGUI.SetTutorial(3, 0);
			tutorial = -20;
		}
		else if (tutorial == -20)
		{
			ui_ingame_gui.gameObject.SetActive(true);
			script_OnGUI.SetTutorial(4, 0);
			tutorial = -1;
		}
		GC.Collect();
	}

	public void LoadingFinish()
	{
		loadingfinish = true;
		script_spawn.RegenStart();
		script_cha.LoadingFinish();
		exp_height = (1f - chaexp / (float)(chalv * 100)) * 0.125f;
		gauge_exp.UvMove(Vector2.up * exp_height);
		mp_length = (1f - f_soul / 8f) * 0.5f;
		g_mp.localScale = Vector3.one;
		gauge_mp.UvMove(Vector2.right * mp_length);
		num_level.GetComponent<TextMesh>().text = chalv.ToString();
		switch (tutorial)
		{
		case -2:
			ui_ingame_gui.gameObject.SetActive(true);
			script_OnGUI.SetTutorial(1, 0);
			break;
		case -4:
			ui_ingame_gui.gameObject.SetActive(true);
			script_OnGUI.SetTutorial(5, 0);
			break;
		case -3:
			ui_ingame_gui.gameObject.SetActive(true);
			script_OnGUI.SetTutorial(6, 0);
			break;
		}
		Crypto.Save_int_key("tutorial", -1);
	}

	public void ResetPower()
	{
		chargeon = false;
		f_charge = 0f;
		gauge_power.UvMove(Vector2.zero);
		g_power.gameObject.SetActive(false);
	}

	public void PowerCharge()
	{
		chargeon = true;
		g_power.gameObject.SetActive(true);
	}

	public void GrabCharge()
	{
		g_power.gameObject.SetActive(true);
		f_charge += 0.02f;
		gauge_power.UvMove(Vector2.right * (0f - f_charge));
	}

	public void GainCoin(int a)
	{
		coin += a;
		dropcoin += a;
		Crypto.Property_change(a, false);
	}

	public void GainJade(int a)
	{
		jade += a;
		dropjade += a;
		Crypto.Property_change(a, true);
	}

	public bool GainSoul(float _amount)
	{
		bool result = false;
		f_soul += _amount;
		f_soul = Mathf.Clamp(f_soul, 0f, 8f);
		if ((int)f_soul != soul)
		{
			soul = (int)f_soul;
			mp_length = (1f - (float)soul / 8f) * 0.5f;
			gauge_mp.UvMove(Vector2.right * mp_length);
			result = true;
		}
		script_icon.SoulMeasure(soul);
		return result;
	}

	public bool GetExp(int _grab)
	{
		bool flag = false;
		script_cha.KillEnemy();
		flag = GainSoul(soulgain);
		chaexp = script_cha.exp;
		chalv = script_cha.level;
		killcount++;
		totalkillcount++;
		if (play_kind <= 5)
		{
			if (infinitymode)
			{
				if (killcount >= 10)
				{
					stage_progress--;
					gauge_stage.UvMove(Vector2.right * (1f / 32f) * stage_progress);
					killcount = 0;
				}
			}
			else if (killcount >= 15)
			{
				stage_progress--;
				gauge_stage.UvMove(Vector2.right * (1f / 32f) * stage_progress);
				killcount = 0;
			}
		}
		exp_height = (1f - chaexp / (float)(chalv * 100)) * 0.125f;
		gauge_exp.UvMove(Vector2.up * exp_height);
		if (chalv != chaprevlv)
		{
			UnityEngine.Object.Instantiate(pt_levelup, new Vector3(-1.35f, 2.84f, 1f), Quaternion.identity);
			num_level.GetComponent<TextMesh>().text = chalv.ToString();
			chaprevlv = chalv;
			Crypto.Save_int_key("changelevel", 1);
		}
		if (tutorial == -2)
		{
			ui_ingame_gui.gameObject.SetActive(true);
			script_OnGUI.SetTutorial(2, 0);
			tutorial = -10;
		}
		return flag;
	}

	public void PauseOn()
	{
		if (loadingfinish)
		{
			script_OnGUI.PauseOn();
		}
	}

	public void Resurrection()
	{
		coin = Crypto.Load_int_key("n17");
		jade = Crypto.Load_int_key("n24");
	}

	public void Damaged()
	{
		hp_length += 0.0625f;
		gauge_hp.UvMove(Vector2.right * hp_length);
		damagecount++;
		if (damagecount >= 3)
		{
			WaveSet(-1);
			script_cha.MissionFail();
			script_cha.StopControl();
		}
	}

	public void GameOver()
	{
		int num = Crypto.Load_int_key("death");
		num++;
		Crypto.Save_int_key("death", num);
		ui_ingame_gui.gameObject.SetActive(true);
		script_OnGUI.ChanceOn();
	}

	public void StatUpdate_sp(float _sp)
	{
		chasp = _sp;
		sp_length = (1f - chasp / chamaxsp) * 0.5f;
		if (chasp >= 50f)
		{
			gauge_sp.UvMove(Vector2.right * sp_length);
		}
		else
		{
			gauge_sp.UvMove(Vector2.right * sp_length - Vector2.up * (1f / 32f));
		}
		if (cur_general != -1 && !generaldead)
		{
			script_icon.ShortSp(chasp);
		}
	}

	public void StatUpdate_hp(int _hp, int _maxhp)
	{
		float num = 0f;
		if (cur_difficulty != 2)
		{
			chahp = _hp;
			chamaxhp = _maxhp;
			num = 1f - (float)chahp / (float)chamaxhp;
			hp_length = num * 0.5f;
			gauge_hp.UvMove(Vector2.right * hp_length);
		}
	}

	private void Update()
	{
		if (chargeon)
		{
			if (f_charge < 0.5f)
			{
				f_charge += Time.deltaTime * 0.6f;
			}
			else
			{
				f_charge = 0f;
				script_cha.Eximpact();
				chargeon = false;
				g_power.gameObject.SetActive(false);
			}
			gauge_power.UvMove(Vector2.right * (0f - f_charge));
		}
		if (returnmap)
		{
			if (finishdelay < 2f)
			{
				finishdelay += Time.deltaTime;
			}
			else
			{
				Application.LoadLevel("Result");
			}
		}
		if (cur_difficulty == 1)
		{
			playtime -= Time.deltaTime;
			if (playtime < 0f)
			{
				WaveSet(-1);
			}
		}
		if (gauge_scalechange)
		{
			g_hp.localScale = Vector3.MoveTowards(g_hp.localScale, Vector3.one, Time.deltaTime * 8f);
			if (g_hp.localScale == Vector3.one)
			{
				gauge_scalechange = false;
			}
		}
	}
}
