using UnityEngine;

public class Icon_Skill : MonoBehaviour
{
	private const int MAXSLOT = 5;

	private const int MAXPET = 2;

	public Transform ef_activeskill;

	public Transform pack;

	public Transform icon_pet_folder;

	private Transform mytransform;

	private Transform icon_pause;

	private MakeUI script_pack;

	private int soulamount;

	private float[] _duration = new float[2];

	private int[] cur_skill_grade = new int[5];

	private int[] pet_activeskill = new int[2];

	private int[] pet_passiveskill = new int[2];

	private int[] pet_hunger = new int[2];

	private int[] skill_slot = new int[5];

	private float[] skill_colltime = new float[5];

	private short[] skill_soulcost = new short[6];

	public int[] isskillready = new int[6] { 1, 1, 1, 1, 1, 1 };

	public bool[] ispetready = new bool[2];

	private int[] skill_use = new int[5];

	private int[] pet_skill_use = new int[2];

	private Transform[] clone_skillicon = new Transform[5];

	private Transform[] clone_peticon = new Transform[2];

	private Transform[] clone_fillbox = new Transform[6];

	private Transform icon_shortsp;

	private Vector3 skill_iconpos = new Vector3(1.4f, 2.6f, 2f);

	private Vector3 movepos = Vector3.right * 0.3f;

	private Vector3 pet_iconpos = new Vector3(-1.4f, 2f, 2f);

	private float duration_delay;

	private bool timereduce;

	private bool generalskill_exist;

	private int currentpetskill;

	public bool move_icon_skill;

	public bool move_icon_pet;

	private int current_costume;

	private Cha_Control script_cha;

	private void Awake()
	{
		mytransform = base.transform;
		cur_skill_grade = PlayerPrefsX.GetIntArray("n22");
		pet_activeskill = PlayerPrefsX.GetIntArray("n23");
		pet_passiveskill = PlayerPrefsX.GetIntArray("n27");
		pet_hunger = PlayerPrefsX.GetIntArray("n25");
		skill_slot = PlayerPrefsX.GetIntArray("skill_slot");
		script_pack = pack.GetComponent<MakeUI>();
		script_cha = GameObject.FindWithTag("Player").GetComponent<Cha_Control>();
		current_costume = Crypto.Load_int_key("n05");
	}

	private void Start()
	{
		DB_PetSkill component = GameObject.FindWithTag("ui").GetComponent<DB_PetSkill>();
		DB_Skill component2 = GameObject.FindWithTag("ui").GetComponent<DB_Skill>();
		for (int i = 0; i < 5; i++)
		{
			if (skill_slot[i] >= 0)
			{
				skill_colltime[i] = component2.ss[skill_slot[i], cur_skill_grade[skill_slot[i]]]._cooltime;
				if (current_costume != 15)
				{
					skill_soulcost[i] = component2.ss[skill_slot[i], cur_skill_grade[skill_slot[i]]]._soulprice;
				}
				Vector2 vector = new Vector2(0.125f * (float)(skill_slot[i] % 8), 0.125f * (float)(skill_slot[i] / 8));
				clone_skillicon[i] = script_pack.CreatCustomPlane(Vector2.one * 0.16f, 0.15f, skill_iconpos, vector, vector + Vector2.one * 0.125f, "skill_icon", "Icon_Skill_p", 0f, 1);
				clone_fillbox[i] = script_pack.CreatCustomPlane(Vector2.one * 0.16f, 0f, skill_iconpos - Vector3.forward * 0.5f, new Vector2(0.625f, 0.25f), new Vector2(0.6875f, 0.3125f), "fillbox_skill", "Icon_FillBox", 0f, 1);
				clone_skillicon[i].GetComponent<Icon_Skill_p>().SkillKind(i, skill_slot[i], false, skill_soulcost[i]);
				clone_fillbox[i].GetComponent<Icon_FillBox>().SkillKind(i, skill_colltime[i]);
				skill_iconpos -= Vector3.up * 0.32f;
			}
		}
		for (int j = 0; j < 2; j++)
		{
			_duration[j] = component.ps[j, pet_activeskill[j]]._duration;
			Vector2 vector2 = new Vector2(0.75f + 0.125f * (float)j, 0.25f);
			clone_peticon[j] = script_pack.CreatCustomPlane(Vector2.one * 0.16f, 0.15f, Vector3.one * 9f, vector2, vector2 + Vector2.one * 0.125f, "pet_icon", "Icon_Skill_p", 0f, 2);
			clone_peticon[j].GetComponent<Icon_Skill_p>().SkillKind(0, j, true, 0);
		}
		icon_pause = script_pack.CreatCustomPlane(Vector2.one * 0.16f, 0.15f, new Vector3(1.38f, 2.9f, 2f), new Vector2(0.625f, 0.75f), new Vector2(0.75f, 0.875f), "icon_pause", "Icon_Skill_p", 0f, 0);
		icon_pause.GetComponent<Icon_Skill_p>().ThisisPause();
		icon_shortsp = script_pack.CreatCustomPlane(Vector2.one * 0.25f, 0f, new Vector3(-1.37f, 2.5f, 1.8f), new Vector2(0.625f, 0.625f), new Vector2(0.75f, 0.75f), "icon_shortsp", null, 0f, 0);
		icon_shortsp.gameObject.SetActive(false);
		script_cha.SetPetSkillLV(component.ps[1, pet_passiveskill[1]]._passive, component.ps[0, pet_activeskill[0]]._attackpoint, component.ps[1, pet_activeskill[1]]._attackpoint);
		skill_use = PlayerPrefsX.GetIntArray("skill_use");
		pet_skill_use = PlayerPrefsX.GetIntArray("pet_skill_use");
		PetSkill_Generation();
	}

	public void Set_General(short _soulcost, float _cooltime, short _generalkind)
	{
		clone_fillbox[5] = script_pack.CreatCustomPlane(Vector2.one * 0.16f, 0f, Vector3.one * 5f, new Vector2(0.625f, 0.25f), new Vector2(0.6875f, 0.3125f), "fillbox_skill", "Icon_FillBox", 0f, 0);
		clone_fillbox[5].GetComponent<Icon_FillBox>().SkillKind(5, _cooltime);
		skill_soulcost[5] = _soulcost;
		generalskill_exist = true;
	}

	public void ResetCooltime_general()
	{
		isskillready[5] = 0;
		clone_fillbox[5].GetComponent<Icon_FillBox>().ResetScale();
	}

	public void ShortSp(float _sp)
	{
		if (_sp >= 10f)
		{
			icon_shortsp.gameObject.SetActive(false);
		}
		else
		{
			icon_shortsp.gameObject.SetActive(true);
		}
	}

	public void ResetCooltime_skill(int _currentslot)
	{
		skill_use[skill_slot[_currentslot]]++;
		isskillready[_currentslot] = 0;
		clone_fillbox[_currentslot].GetComponent<Icon_FillBox>().ResetScale();
	}

	public void Skill_Possible(int _index)
	{
		if (skill_soulcost[_index] <= soulamount)
		{
			isskillready[_index] = 2;
			return;
		}
		isskillready[_index] = 1;
		clone_fillbox[_index].GetComponent<Icon_FillBox>().SoulLack();
	}

	public void SoulMeasure(int _soul)
	{
		soulamount = _soul;
		for (int i = 0; i < 6; i++)
		{
			if (isskillready[i] > 0)
			{
				if (skill_soulcost[i] <= soulamount)
				{
					isskillready[i] = 2;
					clone_fillbox[i].GetComponent<Icon_FillBox>().SoulFull();
				}
				else
				{
					isskillready[i] = 1;
					clone_fillbox[i].GetComponent<Icon_FillBox>().SoulLack();
				}
			}
		}
	}

	public void PetSkill_Generation()
	{
		int num = 0;
		for (int i = 0; i < 2; i++)
		{
			if (pet_hunger[i] > 0)
			{
				clone_peticon[i].position = pet_iconpos + Vector3.up * -0.32f * num + icon_pet_folder.position;
				ispetready[i] = true;
				num++;
			}
		}
	}

	public void Ef_SkillUse(Vector3 useiconpos)
	{
		ef_activeskill.position = useiconpos - Vector3.forward * 1.2f;
		ef_activeskill.GetComponent<Ef_twirl>().TwirlOn(4, 4, 20, false);
	}

	public void Duration_reduce(int i)
	{
		pet_skill_use[i]++;
		ispetready[i] = false;
		timereduce = true;
		clone_peticon[i].position = Vector3.one * 9f;
		currentpetskill = i;
		pet_hunger[i]--;
		PlayerPrefsX.SetIntArray("n25", pet_hunger);
	}

	public void SaveSkillUse()
	{
		PlayerPrefsX.SetIntArray("skill_use", skill_use);
		PlayerPrefsX.SetIntArray("pet_skill_use", pet_skill_use);
	}

	public void SkillIcon_Move(bool _move)
	{
		move_icon_skill = _move;
	}

	public void PetIcon_Move(bool _move)
	{
		move_icon_pet = _move;
	}

	public void GeneralDead()
	{
		icon_shortsp.gameObject.SetActive(false);
	}

	public void GeneralSkillFillbox(bool _active)
	{
		if (generalskill_exist)
		{
			if (!_active)
			{
				clone_fillbox[5].position = Vector3.one * 5f;
			}
			else
			{
				clone_fillbox[5].position = new Vector3(1.39f, 2.45f, 1.5f);
			}
		}
	}

	private void Update()
	{
		if (timereduce)
		{
			duration_delay += Time.deltaTime;
			if (duration_delay >= _duration[currentpetskill])
			{
				duration_delay = 0f;
				timereduce = false;
				script_cha.PetSkillFinish(currentpetskill);
			}
		}
		if (move_icon_skill)
		{
			mytransform.position = Vector3.Lerp(mytransform.position, movepos, Time.deltaTime * 9f);
		}
		else
		{
			mytransform.position = Vector3.Lerp(mytransform.position, Vector3.zero, Time.deltaTime * 12f);
		}
		if (move_icon_pet)
		{
			icon_pet_folder.position = Vector3.Lerp(icon_pet_folder.position, -movepos, Time.deltaTime * 9f);
		}
		else
		{
			icon_pet_folder.position = Vector3.Lerp(icon_pet_folder.position, Vector3.zero, Time.deltaTime * 12f);
		}
	}
}
