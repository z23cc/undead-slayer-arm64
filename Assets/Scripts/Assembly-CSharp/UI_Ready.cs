using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Ready : MonoBehaviour
{
	public Texture2D ci;

	public Texture2D review_icon;

	public Texture2D txt_loading;

	public GUISkin basicSkin;

	private short step = 0;

	private int language;

	private float shutdowndelay;

	private short islogin;

	private void Awake()
	{
		language = PlayerPrefs.GetInt("language");
		Crypto.Init();
	}

	private void Start()
	{
		CmBillingAndroid.Instance.InitializeApp();
		if (CmBillingAndroid.Instance.IsMusicEnabled())
		{
			Debug.Log("IsMusicEnabled=true");
			PlayerPrefs.SetFloat("vol_master", 1f);
		}
		else
		{
			Debug.Log("IsMusicEnabled=false");
			PlayerPrefs.SetFloat("vol_master", 0f);
		}
		InvokeRepeating("NextScreen", 1.2f, 1.5f);
	}

	private void NextScreen()
	{
		step++;
	}

	private void OnGUI()
	{
		GUI.skin = basicSkin;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3((float)Screen.width / 960f, (float)Screen.height / 640f, 1f));
		if (step == 1)
		{
			step = 2;
			CancelInvoke();
			SceneManager.LoadScene("Intro");
		}
		if (step >= 1)
		{
			if (txt_loading != null)
			{
				GUI.DrawTexture(Crypto.Rect2(370f, 292f, 100f, 25f), txt_loading);
			}
		}
		else if (ci != null)
		{
			GUI.DrawTexture(Crypto.Rect2(112f, 96f, 256f, 128f), ci);
		}
	}
}
