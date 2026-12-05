using System;

public static class TimeControl
{
	private const int MAXWORK = 2;

	public static DateTime[] work_starttime = new DateTime[2];

	public static string[] string_starttime = new string[2];

	public static TimeSpan difference;

	public static void InitStart()
	{
		string_starttime = PlayerPrefsX.GetStringArray("work_starttime");
		long[] array = new long[2];
		for (int i = 0; i < 2; i++)
		{
			array[i] = Convert.ToInt64(string_starttime[i]);
			work_starttime[i] = DateTime.FromBinary(array[i]);
		}
	}

	public static void SetDelay(int _index)
	{
		string_starttime = PlayerPrefsX.GetStringArray("work_starttime");
		work_starttime[_index] = DateTime.Now;
		string_starttime[_index] = work_starttime[_index].ToBinary().ToString();
		PlayerPrefsX.SetStringArray("work_starttime", string_starttime);
	}

	public static void EraseAll()
	{
		string_starttime = new string[2];
		work_starttime = new DateTime[2];
		for (int i = 0; i < 2; i++)
		{
			work_starttime[i] = DateTime.Now;
			string_starttime[i] = work_starttime[i].ToBinary().ToString();
		}
		PlayerPrefsX.SetStringArray("work_starttime", string_starttime);
	}

	public static int SubtractDelay(int _index)
	{
		difference = DateTime.Now.Subtract(work_starttime[_index]);
		int num = 0;
		if (difference.TotalMinutes > 10000.0)
		{
			return 10000;
		}
		if (difference.TotalMinutes < 0.0)
		{
			return 0;
		}
		return (int)difference.TotalMinutes;
	}

	private static void GameQuit()
	{
		for (int i = 0; i < 2; i++)
		{
			string_starttime[i] = work_starttime[i].ToBinary().ToString();
		}
		PlayerPrefsX.SetStringArray("work_starttime", string_starttime);
	}
}
