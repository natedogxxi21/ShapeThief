using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CountdownTimer countdownTimer;
    [SerializeField] private AudioClip purchaseSuccessClip;

    PlayerTouchMovement PlayerMovement => PlayerTouchMovement.Instance;

    [Header("Time Upgrade")]
    [SerializeField] public int timeUpgradeCost = 100;
    [SerializeField] private float extraTime = 30f;

    [Header("Smoke Bomb")]
    [SerializeField] private ParticleSystem SmokeBomb;
    Transform Player => PlayerMovement.transform;
    private GuardVision[] guards;
    [SerializeField] private float blindDuration = 4f;
    [SerializeField] public int SmokeBombCost = 50;

    [Header("Stamina Upgrade")]
    [SerializeField] public int staminaUpgradeCost = 20;
    [SerializeField] private float extraStamina = 25f;

    private bool smokeBombObtained = false;
    //private bool smokeBombUsed = false;

    public void Awake()
    {
        guards = Object.FindObjectsByType<GuardVision>(FindObjectsInactive.Exclude);
    }
    public void Start()
    {
        if (SmokeBomb != null)
        {
            SmokeBomb.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        }

        if (countdownTimer != null && UpgradeStats.BonusTime > 0f)
            countdownTimer.AddTime(UpgradeStats.BonusTime);

        if (PlayerMovement != null && UpgradeStats.BonusStamina > 0f)
            PlayerMovement.UpgradeStamina(UpgradeStats.BonusStamina);
        

        Debug.Log("Smoke Bomb saved: " + UpgradeStats.HasSmokeBomb);

    }

    private void RestoreSmokeBomb()
    {
        smokeBombObtained = UpgradeStats.HasSmokeBomb;
    }


    public bool PurchaseUpgrade(int upgradeIndex)
    {
        bool purchaseSuccessful = false;
		int cost = GetUpgradeCost(upgradeIndex);

		switch (upgradeIndex)
		{
			case 0: // Extra time
				purchaseSuccessful = BuyExtraTime();
				break;

			case 1: // Smoke bomb
				if (UpgradeStats.HasSmokeBomb) purchaseSuccessful = false;
				else if (PlayerStats.Money < SmokeBombCost)
				{
					Debug.Log("You are Broke");
					purchaseSuccessful = false;
				}
				else
				{
					PlayerStats.ChangeMoney(-SmokeBombCost);
					ObtainSmokeBomb();
					purchaseSuccessful = true;
				}
				break;

			case 2: // Extra Stamina
				purchaseSuccessful = BuyStaminaUpgrade();
				break;

			case 3: // Enemy Detection
				if (PlayerStats.Money >= cost)
				{
					PlayerStats.ChangeMoney(-cost);
					print("radius before upgrade: " + PlayerStats.GuardDetectRadius);
					PlayerStats.GuardDetectRadius *= 1.15f;
					print("radius after upgrade: " + PlayerStats.GuardDetectRadius);
					purchaseSuccessful = true;
				}
				break;

			case 4: // Expand Inventory
				if (PlayerStats.Money >= cost)
				{
					PlayerStats.ChangeMoney(-cost);
					PlayerStats.InventorySize++;
					purchaseSuccessful = true;
				}
				break;

			case 5: // Eyes on the Prize
				if (PlayerStats.Money >= cost)
				{
					PlayerStats.ChangeMoney(-cost);
					PlayerStats.EyesOnPrizeUpgrade = true;
					purchaseSuccessful = true;
				}
				break;
		}

        if (purchaseSuccessful && purchaseSuccessClip != null)
        {
            Vector3 soundPos = Camera.main != null ? Camera.main.transform.position : transform.position;
            SFXManager.PlayClip(purchaseSuccessClip, 1f, soundPos, 0f);
        }

        return purchaseSuccessful;
    }
    /* private void OnCollisionEnter(Collision collision)
     {
         BuyExtraTime();
         ObtainSmokeBomb();
         BuyStaminaUpgrade();

         Debug.Log("Smoke Bomb saved: " + UpgradeData.HasSmokeBomb);


     }*/
    public bool BuyExtraTime()
    {
        if (PlayerStats.Money < timeUpgradeCost)
        {
            Debug.Log("Not enough money!");
            return false;
        }

        PlayerStats.ChangeMoney(-timeUpgradeCost);
        UpgradeStats.BonusTime += extraTime;
        countdownTimer.AddTime(extraTime);

        Debug.Log("Time upgrade purchased!");
        return true;
    }

    public void ObtainSmokeBomb()
    {
        if (UpgradeStats.HasSmokeBomb)
            return;

        UpgradeStats.HasSmokeBomb = true;
        smokeBombObtained = true;
		HUD.Instance.smokeButton.button.interactable = true;
       
    }

    public void UseSmokeBomb()
    {
        guards = FindObjectsByType<GuardVision>(FindObjectsInactive.Exclude);
        if (!UpgradeStats.HasSmokeBomb)
            return;

        if (SmokeBomb == null || Player == null)
        {
            return;
        }
        UpgradeStats.HasSmokeBomb = false;
		smokeBombObtained = false;
		HUD.Instance.smokeButton.button.interactable = false;

        SmokeBomb.transform.position = Player.position;
        SmokeBomb.Stop();
        SmokeBomb.Play();

        foreach (GuardVision guard in guards)
        {
            if (guard != null)
                guard.Blind(blindDuration);

        }

    }

    public bool BuyStaminaUpgrade()
    {
        if (PlayerStats.Money < staminaUpgradeCost)
        {
            Debug.Log("Something wronger");
            return false;
        }
        if (PlayerMovement == null)
        {
            Debug.Log("Something wrong");
            return false;
        }
        PlayerStats.ChangeMoney(-staminaUpgradeCost);
        UpgradeStats.BonusStamina += extraStamina;
        PlayerMovement.UpgradeStamina(extraStamina);
        Debug.Log("Stamina upgraded");
        return true;
    }

    public int GetUpgradeCost(int upgradeIndex)
    {
		return upgradeIndex switch
		{
			0 => timeUpgradeCost,
			1 => SmokeBombCost,
			2 => staminaUpgradeCost,
			3 => 30,
			4 => 40,
			5 => 80,
			_ => 0,
		};
	}
}
