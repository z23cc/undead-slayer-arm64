using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 跨场景常驻返回键监听组件，在非暂停且非首场景状态下捕获返回键（Escape）并呼出渠道 SDK 退出确认界面。
/// </summary>
public class Login_again : MonoBehaviour
{
	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && Time.timeScale != 0f && SceneManager.GetActiveScene().buildIndex != 0)
		{
			CmBillingAndroid.Instance.ExitWithUI();
		}
	}
}
