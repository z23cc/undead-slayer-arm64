using UnityEngine;

public class Sk_flybug : MonoBehaviour
{
	private Transform mytransform;

	private float delay;

	private Collider mycollider;

	private bool shootfinish;

	private void Awake()
	{
		mytransform = base.transform;
		mycollider = base.GetComponent<Collider>();
	}

	private void OnEnable()
	{
		shootfinish = false;
		delay = 0f;
		InvokeRepeating("Shoot", 0.5f, 0.3f);
		base.GetComponent<LegacyParticleEmitter>().emit = true;
		mytransform.GetChild(0).GetComponent<LegacyParticleEmitter>().emit = true;
		mycollider.enabled = false;
	}

	public void Shoot()
	{
		mycollider.enabled = false;
		mycollider.enabled = true;
	}

	private void Update()
	{
		delay += Time.deltaTime;
		if (delay > 6f)
		{
			base.gameObject.SetActive(false);
			mytransform.GetChild(0).gameObject.SetActive(false);
		}
		else if (delay > 3f && !shootfinish)
		{
			base.GetComponent<LegacyParticleEmitter>().emit = false;
			mytransform.GetChild(0).GetComponent<LegacyParticleEmitter>().emit = false;
			CancelInvoke("Shoot");
			mycollider.enabled = false;
			shootfinish = true;
		}
	}
}
