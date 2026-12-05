using UnityEngine;

public class PaymentManager : MonoBehaviour
{
	private static PaymentManager _instance;

	public string androidLog = "No Log";

	public AndroidJavaObject activity;

	private void Awake()
	{
		_instance = this;
	}

	private void AndroidLog(string newAndroidLog)
	{
		androidLog = newAndroidLog;
	}
}
