using UnityEngine;

/// <summary>
/// 排行榜数据容器组件，缓存前 30 名玩家的头像、积分与昵称，以及当前玩家的积分、排名与加载状态。
/// </summary>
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
