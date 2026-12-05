using UnityEngine;

public class CmBillingAndroidDemo : MonoBehaviour
{
	private void Awake()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			CmBillingAndroid.Instance.InitializeApp();
			CheckGameBackgroundMusic();
		}
	}

	private void Start()
	{
		Billing("000");
	}

	public static void CheckGameBackgroundMusic()
	{
		if (CmBillingAndroid.Instance.IsMusicEnabled())
		{
			Debug.Log("IsMusicEnabled=true");
		}
		else
		{
			Debug.Log("IsMusicEnabled=false");
		}
	}

	private void OnBillingResult(string result)
	{
		Debug.Log("BillingResult=" + result);
		string[] array = result.Split('|');
		if ("3" == array[1])
		{
			CmBillingAndroid.Instance.ExitWithUI();
		}
	}

	public static void Billing(string index)
	{
		if (!CmBillingAndroid.Instance.GetActivateFlag(index))
		{
			CmBillingAndroid.Instance.DoBilling(true, false, "000", "Main Camera", "OnBillingResult");
		}
	}
}
