using UnityEngine;

public class Ef_boom : MonoBehaviour
{
	private Transform mytransform;

	private LegacyParticleEmitter myparticle;

	private Material mymaterial;

	private Collider mycollider;

	public Texture2D[] pttex = new Texture2D[3];

	private void Awake()
	{
		mytransform = base.transform;
		myparticle = base.GetComponent<LegacyParticleEmitter>();
		mymaterial = base.GetComponent<Renderer>().sharedMaterial;
		mycollider = base.GetComponent<Collider>();
	}

	public void SetTex(int _index, Vector3 _pos, bool _collider)
	{
		_pos[1] = 0.02f;
		mytransform.position = _pos;
		myparticle.emit = false;
		myparticle.ClearParticles();
		myparticle.emit = true;
		mymaterial.SetTexture("_MainTex", pttex[_index]);
		if (_collider)
		{
			mycollider.enabled = true;
		}
		Invoke("EmitStop", 0.5f);
	}

	private void EmitStop()
	{
		myparticle.emit = false;
		mycollider.enabled = false;
		mytransform.position = Vector3.up * 11f;
	}
}
