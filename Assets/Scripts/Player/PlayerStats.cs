using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Events;

public partial class PlayerStats : MonoBehaviour
{
	// Stats
	[AutoStaticsCleanup]
	public static int Money { get; private set; }
	[AutoStaticsCleanup]
	static int inventorySize = BaseInventorySize;
	public static int InventorySize { get => inventorySize; set
		{
			inventorySize = value;
			HUD.Instance.RedrawInventory();
		} }
	const int BaseInventorySize = 5;
	[AutoStaticsCleanup]
	public static float GuardDetectRadius { get; set; } = BaseGuardDetectRadius;
	const int BaseGuardDetectRadius = 10;
	[AutoStaticsCleanup]
	public static bool EyesOnPrizeUpgrade = false;

	// Scores
	[AutoStaticsCleanup]
	public static int TotalMoneyCollected { get; private set; }
	[AutoStaticsCleanup]
	public static int HighestMoneyCollected { get; private set; }

	// Events
	[AutoStaticsCleanup]
	public static MoneyChangedEvent OnMoneyChanged = new();
	public class MoneyChangedEvent : UnityEvent<int, int> { };


	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void LoadHighScore()
	{
		HighestMoneyCollected = PlayerPrefs.GetInt("HighScore", 0);
		Exit_Level.levelHighScore = PlayerPrefs.GetInt("LevelScore", 1);
		Debug.Log("Loaded High Score: " + HighestMoneyCollected);
	}

	public static void ChangeMoney(int deltaMoney)
	{
		int prev = Money;
		Money += deltaMoney;


		if (deltaMoney > 0)
			TotalMoneyCollected += deltaMoney;

		if (TotalMoneyCollected > HighestMoneyCollected)
		{
			HighestMoneyCollected += deltaMoney;
			PlayerPrefs.SetInt("HighScore", HighestMoneyCollected);
			PlayerPrefs.Save();
			Debug.Log("Saved High Score: " + HighestMoneyCollected);
		}

		if (Exit_Level.levelHighScore > 0)
		{
			PlayerPrefs.SetInt("LevelScore", Exit_Level.levelHighScore);
			PlayerPrefs.Save();
		}
		OnMoneyChanged?.Invoke(prev, Money);
	}

	public static void ResetMoney()
	{
		int previousMoney = Money;
		Money = 0;
		TotalMoneyCollected = 0;
		OnMoneyChanged?.Invoke(previousMoney, Money);
	}

	// For use when a new game starts
	public static void ResetAllStats()
	{
		ResetMoney();
		InventorySize = BaseInventorySize;
		GuardDetectRadius = BaseGuardDetectRadius;
		EyesOnPrizeUpgrade = false;
	}

	public static void DeleteHighScore()
	{
		HighestMoneyCollected = 0;
		Exit_Level.levelHighScore = 1;
		PlayerPrefs.DeleteKey("HighScore");
		PlayerPrefs.DeleteKey("LevelScore");
	}
}

