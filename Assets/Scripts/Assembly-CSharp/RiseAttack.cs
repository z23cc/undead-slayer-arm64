using UnityEngine;

public class RiseAttack : MonoBehaviour
{
	public float emitfinish_time;

	public float destroy_time;

	public float movespeed;

	private Transform mytransform;

	private Collider mycollider;

	private void Awake()
	{
		mytransform = base.transform;
		mycollider = base.GetComponent<Collider>();
	}

	private void OnEnable()
	{
		Invoke("EmitFinish", emitfinish_time);
		Invoke("DestroyEmitter", destroy_time);
		mycollider.enabled = true;
		base.GetComponent<LegacyParticleEmitter>().emit = true;
	}

	public void EmitFinish()
	{
		base.GetComponent<LegacyParticleEmitter>().emit = false;
		mycollider.enabled = false;
	}

	public void DestroyEmitter()
	{
		base.gameObject.SetActive(false);
	}

	private void Update()
	{
		mytransform.position += mytransform.up * Time.deltaTime * movespeed;
	}
}
