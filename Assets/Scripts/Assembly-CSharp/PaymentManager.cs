using UnityEngine;

/// <summary>
/// Android 支付回调与原生日志接收管理组件，维护单例引用、原生 Activity 对象及支付日志字符串。
/// </summary>
public class PaymentManager : MonoBehaviour
{
	private static PaymentManager _instance;

	public string androidLog = "No Log";

	public AndroidJavaObject activity;

	private void Awake()
	{
		_instance = this;
	}

	/// <summary>
	/// 供 Android 原生侧通过 UnitySendMessage 回调更新支付日志内容。
	/// </summary>
	private void AndroidLog(string newAndroidLog)
	{
		androidLog = newAndroidLog;
	}
}
