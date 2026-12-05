using UnityEngine;

public class Bullet_particle : MonoBehaviour
{
	public float start_delay;

	public float active_delay;

	public float disable_delay;

	private float current_time;

	private LegacyParticleEmitter myemitter;

	private Collider mycollider;

	private bool colliderexist;

	private void Awake()
	{
		myemitter = base.GetComponent<LegacyParticleEmitter>();
		if ((bool)base.GetComponent<Collider>())
		{
			mycollider = base.GetComponent<Collider>();
			colliderexist = true;
		}
		base.gameObject.SetActive(false);
	}

	private void OnEnable()
	{
		current_time = 0f;
		myemitter.emit = false;
		if (colliderexist)
		{
			mycollider.enabled = false;
		}
	}

	private void Update()
	{
		current_time += Time.deltaTime;
		if (current_time >= disable_delay)
		{
			base.gameObject.SetActive(false);
		}
		if (current_time >= active_delay)
		{
			myemitter.emit = false;
			if (colliderexist)
			{
				mycollider.enabled = false;
			}
		}
		else if (current_time >= start_delay)
		{
			myemitter.emit = true;
			if (colliderexist)
			{
				mycollider.enabled = true;
			}
		}
	}
}
