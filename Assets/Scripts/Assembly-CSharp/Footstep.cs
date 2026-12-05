using UnityEngine;

public class Footstep : MonoBehaviour
{
	private Cha_Control script_cha;

	private int chamovestat;

	private bool turnon;

	private float s_delay;

	private LegacyParticleEmitter myparticle;

	private void Start()
	{
		myparticle = base.GetComponent<LegacyParticleEmitter>();
		script_cha = base.transform.parent.GetComponent<Cha_Control>();
		base.GetComponent<LegacyParticleEmitter>().emit = false;
	}

	private void Update()
	{
		if (s_delay > 0.5f)
		{
			chamovestat = script_cha.chamovestat;
			if (chamovestat == 2)
			{
				if (!turnon)
				{
					turnon = true;
					myparticle.emit = true;
				}
			}
			else
			{
				turnon = false;
				myparticle.emit = false;
			}
		}
		else
		{
			s_delay += Time.deltaTime;
		}
	}
}
