using UnityEngine;

public class Icon_Skill_p : MonoBehaviour
{
	private UI_Ingame script_IngameUI;

	private Cha_Skill script_chaskill;

	private Icon_Skill script_skillcontrol;

	private int currentSkill = -1;

	private int slotindex;

	private int soulcost = 1;

	private int isskillready;

	private bool ispetready;

	private bool pause;

	public bool general;

	public bool g_skill;

	private bool thisispet;

	private bool clickon;

	private void Start()
	{
		script_chaskill = GameObject.FindWithTag("Player").GetComponent<Cha_Skill>();
		script_skillcontrol = GameObject.FindWithTag("icon_skill").GetComponent<Icon_Skill>();
		script_IngameUI = GameObject.FindWithTag("ui").GetComponent<UI_Ingame>();
	}

	public void SkillKind(int _slotindex, int _kind, bool _ispet, short _soulcost)
	{
		slotindex = _slotindex;
		currentSkill = _kind;
		thisispet = _ispet;
		soulcost = _soulcost;
	}

	public void ThisisPause()
	{
		pause = true;
	}

	public bool SkillColliderOn()
	{
		clickon = false;
		if (general)
		{
			clickon = script_IngameUI.CallGeneral(0);
		}
		else if (g_skill)
		{
			isskillready = script_skillcontrol.isskillready[5];
			if (isskillready == 2)
			{
				script_chaskill.SkillOn(currentSkill, true);
				script_skillcontrol.ResetCooltime_general();
				script_IngameUI.GainSoul(-soulcost);
				clickon = true;
			}
		}
		else if (pause)
		{
			script_IngameUI.PauseOn();
		}
		else if (!thisispet)
		{
			if (script_skillcontrol.move_icon_skill)
			{
				return clickon;
			}
			isskillready = script_skillcontrol.isskillready[slotindex];
			if (isskillready == 2)
			{
				script_skillcontrol.Ef_SkillUse(base.transform.position);
				script_skillcontrol.ResetCooltime_skill(slotindex);
				script_IngameUI.GainSoul(-soulcost);
				script_chaskill.SkillOn(currentSkill, false);
				clickon = true;
			}
		}
		else
		{
			if (script_skillcontrol.move_icon_pet)
			{
				return clickon;
			}
			ispetready = script_skillcontrol.ispetready[currentSkill];
			if (ispetready)
			{
				script_skillcontrol.Ef_SkillUse(base.transform.position);
				script_skillcontrol.Duration_reduce(currentSkill);
				script_chaskill.PetSkillOn(currentSkill);
				clickon = true;
			}
		}
		return clickon;
	}
}
