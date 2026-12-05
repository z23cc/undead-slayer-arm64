using UnityEngine;

public class Cam_island : MonoBehaviour
{
	private Transform mytransform;

	public Transform bg;

	private bool next;

	public Texture2D txt_loading;

	private void Awake()
	{
		mytransform = base.transform;
	}

	private void Update()
	{
		if (!next)
		{
			mytransform.position -= Vector3.forward * Time.deltaTime * 0.1f;
			if (mytransform.position.z < -0.7f)
			{
				next = true;
				Application.LoadLevel("Stage");
			}
			bg.position = Vector3.Lerp(bg.position, Vector3.up * 0.5f, Time.deltaTime * 0.5f);
		}
	}

	private void OnGUI()
	{
		GUI.matrix = Matrix4x4.Scale(new Vector3((float)Screen.width / 960f, (float)Screen.height / 640f, 1f));
		if (next)
		{
			GUI.DrawTexture(Crypto.Rect2(370f, 286f, 100f, 25f), txt_loading);
		}
	}
}
