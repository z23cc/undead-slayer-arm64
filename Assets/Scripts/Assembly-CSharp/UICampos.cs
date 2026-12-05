using UnityEngine;

public class UICampos : MonoBehaviour
{
	private void Start()
	{
		base.GetComponent<Camera>().projectionMatrix = Matrix4x4.Ortho(-1.8f, 1.8f, -1.2f, 1.2f, 0.3f, 5f);
		base.transform.position = PlayerPrefsX.GetVector3("uiCampos");
	}

	private void Update()
	{
	}
}
