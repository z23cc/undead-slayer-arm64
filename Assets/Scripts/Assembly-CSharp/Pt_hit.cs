using UnityEngine;

public class Pt_hit : MonoBehaviour
{
	private bool pton;

	private float s_delay;

	private LegacyParticleEmitter myparticle;

	private void Start()
	{
		myparticle = base.GetComponent<LegacyParticleEmitter>();
		myparticle.emit = false;
	}

	public void ParticleOn()
	{
		myparticle.emit = true;
		pton = true;
	}

	private void Update()
	{
		if (pton)
		{
			if (s_delay > 0.1f)
			{
				myparticle.emit = false;
				pton = false;
				s_delay = 0f;
			}
			else
			{
				s_delay += Time.deltaTime;
			}
		}
	}
}
