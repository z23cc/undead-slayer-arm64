using UnityEngine;

public class RankingManager : MonoBehaviour
{
	private const int MAXRANKING = 30;

	public Texture2D[] userimg = new Texture2D[30];

	public int[] userpoint = new int[30];

	public string[] username = new string[30];

	public int mypoint;

	public int mygrade;

	public bool loadfinish;
}
