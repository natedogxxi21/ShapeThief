
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.Scripting.LifecycleManagement;
using Unity.Burst;

public partial class Exit_Level : MonoBehaviour
{
	[Header("Exit Requirements")]
	int _additionalMoneyRequired = 20;
	public int additionalMoneyRequired{get => _additionalMoneyRequired; set
		{
			_additionalMoneyRequired = value;
			print(_additionalMoneyRequired);
		}
	}
	[SerializeField] private GameObject seeBehindPad;
	[SerializeField] private bool isTutorial;


	[Header("Upgrade Menu")]
	UpgradeSelectionUI UpgradeMenu => UpgradeSelectionUI.Instance;

	[Header("UI")]
	public TMP_Text objectiveText;

	DungeonCreator dungeonCreator;
	DungeonSpawnManager spawnManager;

	public static int levelHighScore = 1;

	[AutoStaticsCleanup]
	public static int currentLevel = 1;


	public static int nextUpgradeMoney;
	private bool upgradeMenuOpen;
	private bool playerInsidePad;

	void Awake()
	{
		// Require additional money from the player's current balance.
		nextUpgradeMoney = PlayerStats.Money + additionalMoneyRequired;

		



		if (objectiveText != null)
			objectiveText.gameObject.SetActive(false);

		if (seeBehindPad != null)
			seeBehindPad.SetActive(false);

		StartCoroutine(WaitForPlayerCoroutine());

		if (!isTutorial)
		{
			//Nathan code, GetComponents from these two codes so that the dungeon can be fully reloaded in a new function.
			dungeonCreator = GameObject.FindGameObjectWithTag("DungeonCreator").GetComponent<DungeonCreator>();
			spawnManager = GameObject.FindGameObjectWithTag("PrefabSpawner").GetComponent<DungeonSpawnManager>();
		}
	}



	IEnumerator WaitForPlayerCoroutine()
	{
		while (PlayerStats.OnMoneyChanged == null)
			yield return null;

		PlayerStats.OnMoneyChanged.AddListener(OnMoneyChanged);

		OnMoneyChanged(PlayerStats.Money, PlayerStats.Money);
	}

	private void OnMoneyChanged(int prev, int newMoney)
	{
		UpdateExitVisibility();

		// If the player is already standing on the pad,
		// check whether they have reached the next milestone.
		if (playerInsidePad && !upgradeMenuOpen)
			TryOpenUpgradeMenu();
	}

	private void UpdateExitVisibility()
	{
		if (seeBehindPad != null)
			seeBehindPad.SetActive(PlayerStats.Money >= nextUpgradeMoney);
		//Nathan code, Adding this in after closing the Upgrade manu so that the dungeon reloads.
		//RebuildDungeon();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.transform.root.CompareTag("Player"))
			return;

		playerInsidePad = true;
		TryOpenUpgradeMenu();
	}

	private void TryOpenUpgradeMenu()
	{
		if (upgradeMenuOpen)
			return;

		if (PlayerStats.Money < nextUpgradeMoney)
		{
			int stillNeeded = nextUpgradeMoney - PlayerStats.Money;

			if (objectiveText != null)
			{
				objectiveText.text = "Need <color=green>$" + stillNeeded + "</color> more!";
				objectiveText.gameObject.SetActive(true);
			}

			return;
		}

		if (objectiveText != null)
			objectiveText.gameObject.SetActive(false);

		if (isTutorial)
		{
			PlayerStats.ResetMoney();
			LoadNextLevel();
			return;
		}

		upgradeMenuOpen = true;

		//Nathan code, I am adding so that the money needed increases over the levels.

		UpgradeMenu.OpenUpgradeMenu(() =>
		{
	/*	
			for (int i = 0; i < 5;)
        {
            currentLevel += 1;
            Debug.Log("Level: " + currentLevel);
            
            if (currentLevel == 5 || currentLevel == 10 || currentLevel == 15 || currentLevel == 20 || currentLevel == 25 || currentLevel == 30)
            {
				additionalMoneyRequired += 20;
			}

		}
		*/
			// Require another additional amount after closing.
			nextUpgradeMoney = PlayerStats.Money + additionalMoneyRequired;

			upgradeMenuOpen = false;

			UpdateExitVisibility();

			if (!isTutorial)
			{
				//Nathan code, Adding this in after closing the Upgrade manu so that the dungeon reloads.
				RebuildDungeon();
			}
		});
	}

	private void OnTriggerExit(Collider other)
	{
		if (!other.transform.root.CompareTag("Player"))
			return;

		playerInsidePad = false;

		if (objectiveText != null)
			objectiveText.gameObject.SetActive(false);
	}

	private void LoadNextLevel()
	{

        SceneManager.LoadScene("Nathan Scene");
	}

//function that we will connect to ExitPad initialize.

public void SetAdditionalMoneyRequired(int amount)
	{
		additionalMoneyRequired = amount;
		nextUpgradeMoney = PlayerStats.Money + additionalMoneyRequired;

		UpdateExitVisibility();
	}
	public void RebuildDungeon()
	{
		
		print(currentLevel);
		if (currentLevel >= 1)
		{
			currentLevel++;
			Debug.Log("Current Level: " + currentLevel);

//Not connected to DungeonCreator Initiate Spawn Prefab ExxitPad
			 if (currentLevel == 5 || currentLevel == 10 || currentLevel == 15 || currentLevel == 20 || currentLevel == 25 || currentLevel == 30)
            {
				additionalMoneyRequired += 20;
				Debug.Log ("additionalMoneyRequired Increased!!");
			}

		}
		//connecting additionalMoneyRequired from DungeonCreator.cs to the additionalMoneyRequired in here
		dungeonCreator.additionalMoneyRequired = additionalMoneyRequired;

		//Generates new Dungeon 
		dungeonCreator.CreateDungeon();

		if (levelHighScore >= 1)
		{
			levelHighScore++;
		}


		HUD.Instance.ShowLevel(currentLevel);

		FindAnyObjectByType<CountdownTimer>().ResetTimer();

		Debug.Log("LEVEL UP");

    }
	
	private void OnDestroy()
	{
		PlayerStats.OnMoneyChanged?.RemoveListener(OnMoneyChanged);
	}
}
