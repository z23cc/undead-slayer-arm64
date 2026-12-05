using UnityEngine;

public class CmBillingAndroid
{
	public class BillingResult
	{
		public const string NONE = "0";

		public const string SUCCESS = "1";

		public const string FAILED = "2";

		public const string CANCELLED = "3";
	}

	private static CmBillingAndroid _instance;

	public static CmBillingAndroid Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CmBillingAndroid();
			}
			return _instance;
		}
	}

	public void InitializeApp()
	{
		Debug.Log("[OfflineStub] CmBillingAndroid.InitializeApp()");
	}

	public bool GetActivateFlag(string index)
	{
		return true;
	}

	public void SetActivateFlag(string index, bool flag)
	{
	}

	public bool IsMusicEnabled()
	{
		return true;
	}

	public void DoBilling(bool useSms, bool isRepeated, string index, string gameObject, string runtimeScriptMethod)
	{
		Debug.Log("[OfflineStub] CmBillingAndroid.DoBilling: " + index);
		if (!string.IsNullOrEmpty(gameObject) && !string.IsNullOrEmpty(runtimeScriptMethod))
		{
			GameObject target = GameObject.Find(gameObject);
			if (target != null)
			{
				target.SendMessage(runtimeScriptMethod, index + "|" + BillingResult.SUCCESS, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	public void SyncFeeInfo(string feecode, string pCode)
	{
	}

	public string GetBillingResult(string index)
	{
		return BillingResult.SUCCESS;
	}

	public void ExitWithUI()
	{
		Application.Quit();
	}

	public void Exit()
	{
		Application.Quit();
	}
}
