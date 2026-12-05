using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class Crypto
{
	private static string KEY = "anjueolh";

	private static string IV = "45287112549354892144548565456541";

	private static string deviceid = "abcdefgh";

	public static long memberNo;

	public static int gameNo;

	public static void Init()
	{
		deviceid = SystemInfo.deviceUniqueIdentifier;
		deviceid += "somissu2";
		KEY = deviceid.Substring(0, 8);
	}

	public static void SetGameNo(int _gameNo)
	{
		gameNo = _gameNo;
	}

	public static Rect Rect2(float _posx, float _posy, float _width, float _height)
	{
		return new Rect(_posx * 2f, _posy * 2f, _width * 2f, _height * 2f);
	}

	public static bool Property_change(int _value, bool _jade)
	{
		int num = 0;
		num = ((!_jade) ? Load_int_key("n17") : Load_int_key("n24"));
		if (_value < 0 && num < _value * -1)
		{
			return false;
		}
		if (_jade)
		{
			Save_int_key("n24", num + _value);
		}
		else
		{
			Save_int_key("n17", num + _value);
		}
		return true;
	}

	public static void Save_int_key(string _kind, int _key_int)
	{
		string text = _kind + "hideahidea";
		string value = EncryptString(_key_int.ToString(), KEY + text.Substring(0, 8), IV);
		PlayerPrefs.SetString(_kind, value);
	}

	public static int Load_int_key(string _kind)
	{
		string text = _kind + "hideahidea";
		string str = PlayerPrefs.GetString(_kind);
		if (string.IsNullOrEmpty(str))
		{
			return 0;
		}
		str = DecryptRJ256(Decode(str), KEY + text.Substring(0, 8), IV);
		int parsed;
		return int.TryParse(str, out parsed) ? parsed : 0;
	}

	public static void Save_string_key(string _kind, string _key_string)
	{
		string text = _kind + "hideahidea";
		string value = EncryptString(_key_string, KEY + text.Substring(0, 8), IV);
		PlayerPrefs.SetString(_kind, value);
	}

	public static string Load_string_key(string _kind)
	{
		string text = _kind + "hideahidea";
		string str = PlayerPrefs.GetString(_kind);
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		return DecryptRJ256(Decode(str), KEY + text.Substring(0, 8), IV);
	}

	public static byte[] Decode(string str)
	{
		return Convert.FromBase64String(str);
	}

	public static string DecryptRJ256(byte[] cypher, string KeyString, string IVString)
	{
		byte[] keyBytes = Encoding.UTF8.GetBytes(KeyString);
		byte[] ivBytes = Encoding.UTF8.GetBytes(IVString.Substring(0, 16));
		using (Aes aes = Aes.Create())
		{
			aes.Mode = CipherMode.CBC;
			aes.Key = keyBytes;
			aes.IV = ivBytes;
			using (MemoryStream stream = new MemoryStream(cypher))
			using (CryptoStream cryptoStream = new CryptoStream(stream, aes.CreateDecryptor(keyBytes, ivBytes), CryptoStreamMode.Read))
			using (StreamReader streamReader = new StreamReader(cryptoStream))
			{
				return streamReader.ReadLine();
			}
		}
	}

	public static string EncryptString(string message, string KeyString, string IVString)
	{
		byte[] keyBytes = Encoding.UTF8.GetBytes(KeyString);
		byte[] ivBytes = Encoding.UTF8.GetBytes(IVString.Substring(0, 16));
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.Mode = CipherMode.CBC;
				aes.Key = keyBytes;
				aes.IV = ivBytes;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(keyBytes, ivBytes), CryptoStreamMode.Write))
					using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
					{
						streamWriter.Write(message);
					}
					return Convert.ToBase64String(memoryStream.ToArray());
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("Crypto.EncryptString error: " + ex.Message);
			return null;
		}
	}
}
