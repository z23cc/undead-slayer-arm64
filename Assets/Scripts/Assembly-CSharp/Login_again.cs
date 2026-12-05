using UnityEngine;

public class Login_again : MonoBehaviour
{
	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && Time.timeScale != 0f && Application.loadedLevel != 0)
		{
			CmBillingAndroid.Instance.ExitWithUI();
		}
	}
}
