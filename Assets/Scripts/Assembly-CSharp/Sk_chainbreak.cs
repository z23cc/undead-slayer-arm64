using UnityEngine;

public class Sk_chainbreak : MonoBehaviour
{
	private LegacyParticleEmitter myparticleEmitter;

	private Transform mytransform;

	private Transform pt_exp;

	private float delay_exp;

	private short p_step;

	private SphereCollider childcollider;

	private Collider mycollider;

	private void Awake()
	{
		myparticleEmitter = base.GetComponent<LegacyParticleEmitter>();
		mytransform = base.transform;
		mycollider = base.GetComponent<Collider>();
		pt_exp = mytransform.GetChild(0);
		childcollider = pt_exp.GetComponent<Collider>() as SphereCollider;
	}

	private void Start()
	{
		pt_exp.GetComponent<Rigidbody>().mass = base.GetComponent<Rigidbody>().mass;
		pt_exp.gameObject.SetActive(false);
	}

	private void OnEnable()
	{
		myparticleEmitter.ClearParticles();
		mycollider.enabled = false;
		myparticleEmitter.emit = true;
		delay_exp = 0f;
		InvokeRepeating("RepeatDamage", 0.1f, 0.4f);
		p_step = 0;
		base.GetComponent<AudioSource>().Play();
	}

	private void RepeatDamage()
	{
		mycollider.enabled = false;
		mycollider.enabled = true;
	}

	private void Update()
	{
		delay_exp += Time.deltaTime;
		if (mytransform.position.y < 0.1f)
		{
			mytransform.position += Vector3.up * 0.6f * Time.deltaTime;
		}
		if (p_step == 2)
		{
			if (delay_exp > 4f)
			{
				base.gameObject.SetActive(false);
				pt_exp.gameObject.SetActive(false);
				mytransform.position = Vector3.one * 30f;
				p_step = 0;
			}
		}
		else if (p_step == 1)
		{
			if (delay_exp > 2.5f)
			{
				pt_exp.GetComponent<LegacyParticleEmitter>().emit = false;
				childcollider.enabled = false;
				childcollider.radius = 0.01f;
				p_step = 2;
			}
		}
		else if (p_step == 0 && delay_exp > 2f)
		{
			mycollider.enabled = false;
			CancelInvoke();
			p_step = 1;
			myparticleEmitter.ClearParticles();
			myparticleEmitter.emit = false;
			pt_exp.gameObject.SetActive(true);
			pt_exp.GetComponent<LegacyParticleEmitter>().emit = true;
			childcollider.enabled = true;
			childcollider.radius = 0.7f;
		}
	}
}
