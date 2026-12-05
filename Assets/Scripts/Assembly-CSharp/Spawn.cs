using UnityEngine;

public class Spawn : MonoBehaviour
{
	private const int ENEMY_POOL = 16;

	private const int BOSS_POOL = 11;

	public Transform[] stage = new Transform[11];

	public Transform[] mon_destroy = new Transform[4];

	public Transform[] enemy_source = new Transform[16];

	public Transform[] boss = new Transform[11];

	public Transform general_portrait;

	public Transform collider_ground;

	public Transform cart;

	public Transform tower;

	public Transform barrack;

	public Transform basecamp;

	public Transform tank;

	public Transform plane_staff;

	public Transform pt_soul;

	private Texture prt_general;

	private Texture prt_cha;

	private Transform c_basecamp;

	private Transform[] c_tower = new Transform[6];

	private Transform[] c_barrack = new Transform[6];

	private Transform c_tank;

	private Transform spawnenemy;

	private Transform clone_enemy;

	private Transform clone_Boss;

	private Transform c_stage;

	private Transform c_extraunit;

	private Transform[] enemyset = new Transform[4];

	private Transform[] clone_destroy = new Transform[6];

	private Transform[] clone_soul = new Transform[3];

	public Transform cut_boss;

	public int monnum;

	public short rewardkind;

	public Transform pt_summonfog;

	private int WAVEEMEMYNUM = 40;

	private int totalEnemyNum;

	private int maxEnemyNum = 15;

	private int regen = -1;

	public int wave = 1;

	public int finalstage = 3;

	private float spawndelay = 1f;

	private float set_spawndelay = 1f;

	private float g_hp_length;

	private bool countdown;

	private int play_kind;

	private int bosscount;

	private short cur_stage_index;

	private short infinity_stage_index;

	private int destroy_human_kind;

	private int destroy_beast_kind = 3;

	private int destroy_last_kind;

	private int enemykind;

	private int cur_difficulty;

	public int enemykill;

	public int grappling;

	private Vector3 rndpos;

	private Vector3 temprndpos;

	private int rndpoint;

	private int rndoldpoint = -1;

	private int mapline;

	private short allycount;

	private short general_index;

	private short g_grade;

	private int soulcount;

	private short barrack_count = 6;

	private short tower_count = 6;

	private GameObject last_mon;

	public bool infinitymode;

	private DB_Stage script_stageDB;

	private UI_Ingame script_IngameUI;

	private General_Stat script_generalstat;

	private Gauge_UV script_g_hpgauge;

	private DB_General script_DBgeneral;

	private Icon_Skill script_iconskill;

	private Transform g_hpgauge;

	public Transform icon_dead;

	private Vector3[] spawpoint = new Vector3[8];

	private int[] general_hp = new int[6];

	private short[] bossindex = new short[3];

	private short negativefactor = 1;

	public Texture lightmap_tank;

	private int[] bosskill = new int[12];

	public int cur_general = -1;

	private short bossremain;

	private int summon_amount;

	private Vector3 summonpos = Vector3.zero;

	private void Awake()
	{
		bosskill = PlayerPrefsX.GetIntArray("bosskill");
		cur_difficulty = Crypto.Load_int_key("n14");
		script_stageDB = GetComponent<DB_Stage>();
		int num = Crypto.Load_int_key("cur_stage_kind");
		cur_stage_index = (short)Crypto.Load_int_key("cur_stage_index");
		infinity_stage_index = (short)(cur_stage_index % 90);
		play_kind = Crypto.Load_int_key("play_kind");
		cur_general = Crypto.Load_int_key("cur_general");
		script_generalstat = GetComponent<General_Stat>();
		script_iconskill = GameObject.FindWithTag("icon_skill").GetComponent<Icon_Skill>();
		if (num == 11)
		{
			cur_difficulty = 0;
			infinitymode = true;
			cur_stage_index = 2;
			infinity_stage_index = 2;
			finalstage = 1000;
		}
		else if (play_kind == 6)
		{
			mapline = 5;
			collider_ground.position = new Vector3(0f, -0.01f, 3f);
			collider_ground.localScale = new Vector3(1f, 0f, 6f);
			cur_general = -1;
			c_extraunit = (Transform)Object.Instantiate(cart, Vector3.forward * 0.5f, Quaternion.identity);
			general_portrait.gameObject.SetActive(true);
			general_portrait.GetComponent<Renderer>().material.mainTexture = Resources.Load("prt_cart") as Texture;
			set_spawndelay = 6.5f - (float)cur_stage_index * 0.03f;
			WAVEEMEMYNUM = 200;
			finalstage = 1;
		}
		else if (play_kind == 7)
		{
			mapline = 5;
			collider_ground.position = new Vector3(0f, -0.01f, 3f);
			collider_ground.localScale = new Vector3(1f, 0f, 6f);
			for (int i = 0; i < 3; i++)
			{
				c_tower[2 * i] = (Transform)Object.Instantiate(tower, Vector3.forward * (i * 3) + Vector3.forward * 3f - Vector3.right * 0.5f, Quaternion.Euler(0f, 45f, 0f));
				c_tower[2 * i + 1] = (Transform)Object.Instantiate(tower, Vector3.forward * (i * 3) + Vector3.forward * 3f + Vector3.right * 0.5f, Quaternion.Euler(0f, 45f, 0f));
				c_barrack[2 * i] = (Transform)Object.Instantiate(barrack, Vector3.forward * (i * 3) + Vector3.forward * 2f + Vector3.right * 0.4f, Quaternion.Euler(0f, 225f, 0f));
				c_barrack[2 * i + 1] = (Transform)Object.Instantiate(barrack, Vector3.forward * (i * 3) + Vector3.forward * 1f - Vector3.right * 0.4f, Quaternion.Euler(0f, -225f, 0f));
			}
			c_basecamp = (Transform)Object.Instantiate(basecamp, Vector3.forward * 10f, Quaternion.identity);
			c_tank = (Transform)Object.Instantiate(tank, Vector3.forward * -0.5f, Quaternion.Euler(0f, 180f, 0f));
			set_spawndelay = 3f;
			WAVEEMEMYNUM = 200;
			finalstage = 1;
			InvokeRepeating("RegenAlly", 2f, 2f);
		}
		else
		{
			finalstage = script_stageDB.st[cur_stage_index]._stagenum;
		}
		c_stage = (Transform)Object.Instantiate(stage[num - 1 + mapline], Vector3.zero, Quaternion.identity);
		c_stage.name = "stage";
		c_stage.GetComponent<AudioSource>().volume = PlayerPrefs.GetFloat("vol_bgm");
		rewardkind = script_stageDB.st[infinity_stage_index]._reward;
		if (play_kind == 7)
		{
			c_stage.Find("amap").GetComponent<Renderer>().material.SetTexture("_LightMap", lightmap_tank);
		}
		else if (play_kind <= 5)
		{
			if (play_kind == 5)
			{
				bossremain = script_stageDB.st[cur_stage_index]._bosscount;
			}
			if (infinitymode)
			{
				WAVEEMEMYNUM = 80;
			}
			else if (cur_stage_index == 0)
			{
				WAVEEMEMYNUM = 40;
			}
			else
			{
				WAVEEMEMYNUM = 120;
			}
			for (int j = 0; j < 8; j++)
			{
				spawpoint[j] = c_stage.GetChild(0).GetChild(j).position;
			}
		}
		if (cur_general != -1)
		{
			script_DBgeneral = GetComponent<DB_General>();
			int[] array = new int[6];
			array = PlayerPrefsX.GetIntArray("n13");
			general_hp = PlayerPrefsX.GetIntArray("n33");
			int general = array[cur_general];
			script_generalstat.SetGeneral(general);
			short general_kind = script_generalstat.general_kind;
			short g_maxhp = script_generalstat.g_maxhp;
			g_grade = script_generalstat.g_grade;
			int num2 = general_hp[cur_general];
			if (num2 > g_maxhp)
			{
				num2 = g_maxhp;
			}
			general_index = script_generalstat.general_index;
			short g_maxatk = script_generalstat.g_maxatk;
			float g_atkspd = script_generalstat.g_atkspd;
			float cooltime = script_DBgeneral.gs[general_index]._cooltime - g_atkspd * 40f;
			short soulcost = script_DBgeneral.gs[general_index]._soulcost;
			short voice = script_DBgeneral.gs[general_index]._voice;
			GameObject gameObject = GameObject.FindWithTag("Player");
			gameObject.GetComponent<Cha_Control>().Set_General(script_DBgeneral.gs[general_index]._weapon, general_kind, g_maxhp, g_maxatk, script_generalstat.g_def, g_atkspd, script_generalstat.g_unique, num2, voice);
			if (g_grade < 2)
			{
				Object.Destroy(general_portrait.GetChild(0).gameObject);
			}
			else
			{
				gameObject.GetComponent<Cha_Skill>().Set_General_Skill(g_maxatk, script_DBgeneral.gs[general_index]._skillatk, script_DBgeneral.gs[general_index]._skillkind);
				script_iconskill.Set_General(soulcost, cooltime, general_kind);
			}
			general_portrait.gameObject.SetActive(true);
			prt_general = Resources.Load("prt_general" + (general_index + 1)) as Texture;
			prt_cha = Resources.Load("prt_cha") as Texture;
			general_portrait.GetComponent<Renderer>().material.mainTexture = prt_general;
			general_portrait.GetChild(0).GetComponent<Icon_Skill_p>().SkillKind(0, general_index, false, soulcost);
			if (cur_difficulty != 2)
			{
				g_hpgauge = GameObject.FindWithTag("p_plan").GetComponent<MakeUI>().CreatCustomPlane(new Vector2(0.24f, 0.08f), 0f, new Vector3(-1.39f, 2.36f, 1.8f), new Vector2(0.75f, 0.625f), new Vector2(0.875f, 0.6875f), "general_hp", "Gauge_UV", 0.1f, 0);
				script_g_hpgauge = g_hpgauge.GetComponent<Gauge_UV>();
				g_hp_length = (1f - (float)num2 / (float)g_maxhp) * 0.125f;
				script_g_hpgauge.UvMove(Vector2.right * g_hp_length);
			}
		}
	}

	private void Start()
	{
		for (int i = 0; i < 3; i++)
		{
			clone_destroy[i] = (Transform)Object.Instantiate(mon_destroy[i], Vector3.one * 6f, Quaternion.identity);
			clone_destroy[i + 3] = (Transform)Object.Instantiate(mon_destroy[3], Vector3.one * 6f, Quaternion.identity);
			clone_soul[i] = (Transform)Object.Instantiate(pt_soul, Vector3.one * 31f, Quaternion.identity);
		}
		monnum = 0;
		totalEnemyNum = WAVEEMEMYNUM;
		script_IngameUI = GameObject.FindWithTag("ui").GetComponent<UI_Ingame>();
		enemykill = Crypto.Load_int_key("enemykill");
		grappling = Crypto.Load_int_key("grappling");
	}

	public void TowerBreak(bool istower)
	{
		if (istower)
		{
			tower_count--;
		}
		else
		{
			barrack_count--;
		}
		if (tower_count <= 0 && barrack_count <= 0)
		{
			c_tank.GetComponent<Tank>().HurryUp();
		}
	}

	public Vector3 SetRndPoint()
	{
		if (play_kind == 6)
		{
			temprndpos = c_extraunit.position + Vector3.forward * Random.Range(-1.5f, 1.5f) + Vector3.right * ((float)Random.Range(-1, 1) + 0.5f) * 3f;
		}
		else if (play_kind == 7)
		{
			int num = 0;
			for (int i = 0; i < 6; i++)
			{
				rndpoint = (rndpoint + 1) % 6;
				if (c_barrack[rndpoint] != null)
				{
					temprndpos = c_barrack[rndpoint].position;
					num++;
					break;
				}
			}
			if (num == 0)
			{
				regen = -1;
			}
		}
		else
		{
			rndpoint = Random.Range(0, 8);
			if (rndpoint == rndoldpoint)
			{
				rndpoint = (rndpoint + 1) % 8;
			}
			rndoldpoint = rndpoint;
			temprndpos = spawpoint[rndpoint];
		}
		return temprndpos;
	}

	public void EnemyDead(int _destroy, Vector3 _pos, Texture _tex, Vector3 _scale, Vector3 _forcedir)
	{
		monnum--;
		if (monnum <= 0 && regen == -2)
		{
			script_IngameUI.WaveSet(wave);
			wave++;
		}
		switch (_destroy)
		{
		case 2:
			clone_destroy[destroy_human_kind].position = _pos + _forcedir * 0.15f;
			clone_destroy[destroy_human_kind].rotation = Quaternion.Euler(0f, Random.Range(0, 360), 0f);
			clone_destroy[destroy_human_kind].GetComponent<Mon_Destroy>().TextureChange(_tex, _scale, _destroy);
			clone_destroy[destroy_human_kind].gameObject.SetActive(true);
			destroy_human_kind = (destroy_human_kind + 1) % 3;
			destroy_last_kind = destroy_human_kind;
			break;
		case 1:
			clone_destroy[destroy_beast_kind].position = _pos + _forcedir * 0.15f;
			clone_destroy[destroy_beast_kind].rotation = Quaternion.Euler(0f, Random.Range(0, 360), 0f);
			clone_destroy[destroy_beast_kind].GetComponent<Mon_Destroy>().TextureChange(_tex, _scale, _destroy);
			clone_destroy[destroy_beast_kind].gameObject.SetActive(true);
			destroy_beast_kind = (destroy_beast_kind + 1) % 3 + 3;
			destroy_last_kind = destroy_beast_kind;
			break;
		case 3:
			clone_destroy[destroy_last_kind].position = _pos;
			clone_destroy[destroy_last_kind].rotation = Quaternion.Euler(0f, Random.Range(0, 360), 0f);
			_destroy = ((destroy_last_kind >= 3) ? 1 : 2);
			clone_destroy[destroy_last_kind].GetComponent<Mon_Destroy>().TextureChange(_tex, _scale, _destroy);
			clone_destroy[destroy_last_kind].gameObject.SetActive(true);
			destroy_last_kind = (destroy_last_kind + 1) % 6;
			break;
		default:
			grappling++;
			break;
		}
		enemykill++;
		if (script_IngameUI.GetExp(_destroy))
		{
			clone_soul[soulcount].gameObject.SetActive(true);
			clone_soul[soulcount].position = _pos;
			soulcount = (soulcount + 1) % 3;
		}
	}

	public void CallGeneral(bool _general, int _hp, int _maxhp)
	{
		if (!_general)
		{
			general_portrait.GetComponent<Renderer>().material.mainTexture = prt_general;
			if (g_grade >= 2)
			{
				general_portrait.GetChild(0).gameObject.SetActive(false);
			}
		}
		else
		{
			general_portrait.GetComponent<Renderer>().material.mainTexture = prt_cha;
			if (g_grade >= 2)
			{
				general_portrait.GetChild(0).gameObject.SetActive(true);
			}
		}
		if (cur_difficulty != 2)
		{
			g_hp_length = (1f - (float)_hp / (float)_maxhp) * 0.125f;
			script_g_hpgauge.UvMove(Vector2.right * g_hp_length);
		}
	}

	public void SetBGM(float _vol)
	{
		c_stage.GetComponent<AudioSource>().volume = _vol;
		PlayerPrefs.SetFloat("vol_bgm", _vol);
	}

	public void ChangeBGM()
	{
		c_stage.GetComponent<AudioSource>().clip = Resources.Load("bgm_boss") as AudioClip;
		c_stage.GetComponent<AudioSource>().Play();
	}

	public void RegenStart()
	{
		bosscount = script_stageDB.st[infinity_stage_index]._bosscount;
		if (bosscount > 0)
		{
			bossindex[0] = script_stageDB.st[infinity_stage_index]._boss1;
			bossindex[1] = script_stageDB.st[infinity_stage_index]._boss2;
			bossindex[2] = script_stageDB.st[infinity_stage_index]._boss3;
		}
		totalEnemyNum = WAVEEMEMYNUM;
		regen = 0;
		enemyset[0] = enemy_source[script_stageDB.st[infinity_stage_index]._basemon1];
		enemyset[1] = enemy_source[script_stageDB.st[infinity_stage_index]._basemon2];
		enemyset[2] = enemy_source[script_stageDB.st[infinity_stage_index]._mainmon];
	}

	public void EnemyChange()
	{
		if (set_spawndelay > 0.5f)
		{
			set_spawndelay -= 0.3f;
		}
		if (wave < 5)
		{
			wave++;
		}
		for (int i = 0; i < 3; i++)
		{
			int num = wave + i + cur_stage_index % 10 - 1;
			enemyset[i] = enemy_source[num];
		}
	}

	public void ChangeBoss(Vector3 _pos, Quaternion _rot)
	{
		clone_Boss = (Transform)Object.Instantiate(boss[0], _pos, _rot);
		clone_Boss.GetComponent<AI_Boss01>().SetLevel(cur_stage_index);
	}

	public void BossAppear(short _kind)
	{
		rndpos = SetRndPoint();
		clone_Boss = (Transform)Object.Instantiate(boss[_kind], rndpos, Quaternion.identity);
		clone_Boss.GetComponent<AI_Boss01>().SetLevel(cur_stage_index);
		monnum++;
		countdown = true;
	}

	public void BossCutin(int _enemykind)
	{
		cut_boss.gameObject.SetActive(true);
		cut_boss.GetComponent<Cutin_BossTexture>().SetCutinTexture(_enemykind);
		cut_boss.gameObject.SetActive(true);
		cut_boss.GetComponent<Cutin01>().CutinOn(new Vector3(3f, 2f, 1f), new Vector3(0.5f, 2f, 1f), new Vector3(7f, 7f, 0f), 0.1f, 2.4f, 2.5f, true);
	}

	public void BossKill_Cheat()
	{
		if (clone_Boss != null)
		{
			Object.Destroy(clone_Boss.gameObject);
			monnum--;
		}
	}

	public void Summon(int _amount, Vector3 _summonpos)
	{
		CancelInvoke("Summon_p");
		summon_amount = _amount;
		summonpos = _summonpos;
		InvokeRepeating("Summon_p", 0.1f, 0.5f);
	}

	public void Summon_p()
	{
		if (monnum < maxEnemyNum)
		{
			Vector3 position = summonpos + Random.onUnitSphere * 0.3f;
			position[1] = 0f;
			pt_summonfog.position = position;
			pt_summonfog.GetComponent<LegacyParticleEmitter>().emit = true;
			spawnenemy = enemyset[Random.Range(0, 2)];
			clone_enemy = (Transform)Object.Instantiate(spawnenemy, position, Quaternion.Euler(0f, Random.Range(0, 360), 0f));
			clone_enemy.name = "enemy";
			clone_enemy.GetComponent<AI_Enemy01>().SetLevel(cur_stage_index, play_kind, true);
			monnum++;
		}
		summon_amount--;
		if (summon_amount <= 0)
		{
			CancelInvoke("Summon_p");
			pt_summonfog.position = Vector3.one * 51f;
			pt_summonfog.GetComponent<LegacyParticleEmitter>().emit = false;
		}
	}

	public void BossKill(int _enemykind)
	{
		if (_enemykind == 0)
		{
			bosskill[9]++;
		}
		else
		{
			bosskill[_enemykind]++;
		}
		PlayerPrefsX.SetIntArray("bosskill", bosskill);
		if (!infinitymode && bosscount <= 0)
		{
			bossremain--;
			if (bossremain <= 0)
			{
				script_IngameUI.WaveSet(100);
			}
		}
	}

	public void FinalWave()
	{
		script_IngameUI.WaveSet(finalstage - 1);
		wave = finalstage;
	}

	public void GeneralHP()
	{
		if (cur_general != -1)
		{
			int num = TimeControl.SubtractDelay(1);
			for (int i = 0; i < 6; i++)
			{
				general_hp[i] += (int)((float)num * 0.2f);
			}
			general_hp[cur_general] = GameObject.FindWithTag("Player").GetComponent<Cha_Control>().g_hp;
			PlayerPrefsX.SetIntArray("n33", general_hp);
			TimeControl.SetDelay(1);
		}
	}

	public void GeneralDead()
	{
		if (g_grade >= 2)
		{
			general_portrait.GetChild(0).gameObject.SetActive(false);
		}
		GeneralHP();
		if (cur_difficulty != 2)
		{
			g_hpgauge.gameObject.SetActive(false);
		}
		icon_dead.gameObject.SetActive(true);
	}

	public void RegenAlly()
	{
		if (allycount == 0)
		{
			if (c_tank.position.y >= 10f)
			{
				c_tank.position = Vector3.forward * -0.5f;
				c_tank.gameObject.SetActive(true);
			}
		}
		else if (allycount < 8)
		{
			negativefactor *= -1;
			Object.Instantiate(plane_staff, Vector3.right * Random.Range(0.1f, 0.3f) * negativefactor - Vector3.forward * 0.5f, Quaternion.identity);
		}
		else if (allycount > 12)
		{
			allycount = -1;
		}
		allycount++;
	}

	private void Update()
	{
		if (regen == 0)
		{
			for (int i = 0; i < 3; i++)
			{
				rndpos = SetRndPoint();
				spawnenemy = enemyset[i];
				clone_enemy = (Transform)Object.Instantiate(spawnenemy, rndpos, Quaternion.identity);
				clone_enemy.name = "enemy";
				clone_enemy.GetComponent<AI_Enemy01>().SetLevel(cur_stage_index, play_kind, false);
				monnum++;
				totalEnemyNum--;
			}
			regen = 1;
			countdown = false;
		}
		else if (regen > 0)
		{
			if (spawndelay > 0f)
			{
				spawndelay -= Time.deltaTime;
			}
			else if (totalEnemyNum > 0)
			{
				if (monnum < maxEnemyNum)
				{
					rndpos = SetRndPoint();
					enemykind = Random.Range(0, 100);
					if (enemykind < 45)
					{
						enemykind = 0;
					}
					else if (enemykind < 80)
					{
						enemykind = 1;
					}
					else
					{
						enemykind = 2;
					}
					spawnenemy = enemyset[enemykind];
					clone_enemy = (Transform)Object.Instantiate(spawnenemy, rndpos, Quaternion.identity);
					clone_enemy.name = "enemy";
					clone_enemy.GetComponent<AI_Enemy01>().SetLevel(cur_stage_index, play_kind, false);
					monnum++;
					totalEnemyNum--;
					spawndelay = set_spawndelay;
				}
			}
			else
			{
				if (totalEnemyNum > 0)
				{
					return;
				}
				if (wave >= finalstage)
				{
					if (bosscount > 0)
					{
						spawndelay = 1f;
						BossAppear(bossindex[script_stageDB.st[infinity_stage_index]._bosscount - bosscount]);
						bosscount--;
						if (bosscount <= 0)
						{
							regen = -2;
						}
					}
					else
					{
						regen = -2;
					}
				}
				else if (infinitymode)
				{
					if (bosscount > 0)
					{
						BossAppear(bossindex[script_stageDB.st[infinity_stage_index]._bosscount - bosscount]);
						bosscount--;
						if (bosscount <= 0)
						{
							cur_stage_index += 3;
							infinity_stage_index = (short)(cur_stage_index % 90);
							regen = -2;
						}
					}
					else
					{
						cur_stage_index += 3;
						infinity_stage_index = (short)(cur_stage_index % 90);
						regen = -2;
					}
				}
				else
				{
					regen = -2;
				}
			}
		}
		else if (monnum <= 5 && !countdown)
		{
			for (int j = 0; j < monnum; j++)
			{
				last_mon = GameObject.Find("enemy");
				last_mon.GetComponent<AI_Enemy01>().CountDown();
				last_mon.name = "enemy_confirm";
			}
			countdown = true;
		}
	}
}
