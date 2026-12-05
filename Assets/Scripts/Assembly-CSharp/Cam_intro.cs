using UnityEngine;

public class Cam_intro : MonoBehaviour
{
	private float dx = 0.1f;

	private bool startui;

	public Transform UI_intro;

	private Transform mytransform;

	private void Awake()
	{
		mytransform = base.transform;
	}

	private void Start()
	{
		base.GetComponent<Camera>().orthographicSize = dx;
		mytransform.position = Vector3.right * 1f;
	}

	private void Update()
	{
		mytransform.position = Vector3.Lerp(mytransform.position, Vector3.zero, Time.deltaTime * 1f);
		dx = Mathf.Lerp(dx, 1f, Time.deltaTime);
		base.GetComponent<Camera>().projectionMatrix = Matrix4x4.Ortho(-1.5f * dx, 1.5f * dx, 0f - dx, dx, 0.3f, 5f);
		if (dx > 0.8f && !startui)
		{
			UI_intro.GetComponent<UI_intro>().StartGUI();
			startui = true;
		}
	}
}
