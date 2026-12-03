using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

public partial class HUD : MonoBehaviour
{
	[AutoStaticsCleanup] public static HUD Instance;
	public FloatingJoystick moveJoystick;
	public Transform indicators;
	[SerializeField] ScreenButton shiftButton;
	[SerializeField] ScreenButton storeButton;
	[SerializeField] ScreenButton runButton;
	public ScreenButton smokeButton;
	[SerializeField] TMP_Text moneyCounterText;
	[SerializeField] private TMP_Text levelCounterText;
	private Coroutine levelDisplayCoroutine;
	[SerializeField] ScreenButton inventoryButton;
	[SerializeField] Button inventoryCloseButton;
	[SerializeField] GameObject inventoryPanel;
	[SerializeField] RectTransform inventoryPanelContents;
	[SerializeField] GameObject inventoryPropButtonPrefab;
	[SerializeField] GameObject inventorySlotPrefab;
	[SerializeField] GameObject smokeBombInventoryButton;
	readonly List<Prop> inventory = new();
	public bool InventoryFull => inventory.Count >= PlayerStats.InventorySize;

	static readonly Color activeColor = new(1, .94f, 0);
	static readonly Color normalColor = Color.white;
	[SerializeField] RectTransform collectSymbol;

	[SerializeField] RectTransform[] reservedRects;
	bool inventoryOpen = false;
	Coroutine shiftButtonFlashCoroutine;
	Coroutine storeButtonFlashCoroutine;

	private void Awake() => Instance = this;

	void Start()
	{
		shiftButton.button.onClick.AddListener(ShiftButtonPressed);
		storeButton.button.onClick.AddListener(StoreButtonPressed);
		inventoryButton.button.onClick.AddListener(InventoryButtonPressed);
		inventoryCloseButton.onClick.AddListener(() => { SetInventoryOpen(false); });
		runButton.button.onClick.AddListener(RunButtonPressed);
		smokeButton.button.onClick.AddListener(UseSmokeBomb);
		PlayerShift.Instance.OnShift.AddListener(OnShiftEvent);
		PlayerShift.Instance.OnCollect.AddListener(OnStoreEvent);
		PlayerStats.OnMoneyChanged.AddListener(OnMoneyChanged);
		OnMoneyChanged(PlayerStats.Money, PlayerStats.Money);
		levelCounterText.gameObject.SetActive(false);
		RedrawInventory();
	}

	void Update()
	{
		if (!PlayerShift.Instance.ShiftTimer.Completed)
		{
			shiftButton.label.text = PlayerShift.Instance.ShiftTimer.Remaining.ToString("F1");
			shiftButton.image.fillAmount = 1;
		}
		else if (!PlayerShift.Instance.ShiftCooldownTimer.Completed)
		{
			shiftButton.label.text = "Shift";
			shiftButton.image.fillAmount = PlayerShift.Instance.ShiftCooldownTimer.PercentLeft;
		}
		else
		{
			shiftButton.label.text = "Shift";
			shiftButton.image.fillAmount = 1;
		}

		storeButton.image.fillAmount = !PlayerShift.Instance.CollectCooldownTimer.Completed
													? PlayerShift.Instance.CollectCooldownTimer.PercentLeft
													: 1;

		runButton.label.text = PlayerTouchMovement.Instance.Running ? "Running" : "Walking";
		runButton.image.fillAmount = PlayerTouchMovement.Instance.StaminaPercent;
	}

	public void FlashShiftButton()
	{
		if (shiftButtonFlashCoroutine != null) { StopCoroutine(shiftButtonFlashCoroutine); }
		shiftButtonFlashCoroutine = StartCoroutine(FlashShiftButtonCoroutine());

		IEnumerator FlashShiftButtonCoroutine(float duration = 1)
		{
			shiftButton.image.color = activeColor;
			float timer = duration;
			while (timer > 0)
			{
				timer -= Time.deltaTime;
				Color color = Color.Lerp(normalColor, activeColor, Mathf.Max(0, timer) / duration);
				shiftButton.image.color = color;
				yield return null;
			}
			shiftButton.image.color = normalColor;
		}
	}

	public void FlashStoreButton()
	{
		if (storeButtonFlashCoroutine != null) { StopCoroutine(storeButtonFlashCoroutine); }
		storeButtonFlashCoroutine = StartCoroutine(FlashStoreButtonCoroutine());

		IEnumerator FlashStoreButtonCoroutine(float duration = 1)
		{
			storeButton.image.color = activeColor;
			float timer = duration;
			while (timer > 0)
			{
				timer -= Time.deltaTime;
				Color color = Color.Lerp(normalColor, activeColor, Mathf.Max(0, timer) / duration);
				storeButton.image.color = color;
				yield return null;
			}
			storeButton.image.color = normalColor;
		}
	}

	public void AnimateCollect(ShiftProp prop)
	{
		Vector3 sp = Camera.main.WorldToScreenPoint(prop.transform.position);
		collectSymbol.anchoredPosition = sp;
		collectSymbol.gameObject.SetActive(true);
		StartCoroutine(AnimateCollectCoroutine());

		const float duration = 1.5f;
		IEnumerator AnimateCollectCoroutine()
		{
			float p = 0;
			while (p < 1)
			{
				float t = Mathf.Pow(p, 3);
				collectSymbol.position = Vector3.Lerp(sp, inventoryButton.transform.position, t);
				collectSymbol.localScale = Vector3.one * Mathf.Sin(p * Mathf.PI);
				p += Time.deltaTime / duration;
				yield return null;
			}
			collectSymbol.gameObject.SetActive(false);
		}
	}

	public bool IsScreenPosReserved(Vector2 screenPos)
	{
		string printString = "";
		printString += screenPos;
		foreach (RectTransform rect in reservedRects)
		{
			if (!rect.gameObject.activeInHierarchy)
				continue;

			Vector3[] corners = new Vector3[4];
			rect.GetWorldCorners(corners);
			Vector2 screenBL = corners[0];
			Vector2 screenTR = corners[2];
			printString += "\n" + screenBL + " " + screenTR;

			if (screenPos.x >= screenBL.x && screenPos.x <= screenTR.x &&
				screenPos.y >= screenBL.y && screenPos.y <= screenTR.y)
			{
				return true;
			}
		}

		return false;
	}

	void OnMoneyChanged(int prev, int money)
	{
		moneyCounterText.text = $"${money}";
	}

	void OnShiftEvent() => SetShiftAvailable(PlayerShift.Instance.ShiftAvailable);
	void OnStoreEvent() => SetStoreAvailable(PlayerShift.Instance.CollectAvailable);

	public void SetShiftAvailable(bool ready)
	{
		shiftButton.button.interactable = ready;
		if (ready) { FlashShiftButton(); }
	}

	public void SetStoreAvailable(bool ready)
	{
		storeButton.button.interactable = ready;
		if (ready) { FlashStoreButton(); }
	}

	public void ShiftButtonPressed() => PlayerShift.Instance.Shift();

	public void StoreButtonPressed() => PlayerShift.Instance.Collect();

	public void InventoryButtonPressed() => SetInventoryOpen(!inventoryOpen);
	void SetInventoryOpen(bool open)
	{
		inventoryOpen = open;
		inventoryPanel.SetActive(open);
		if (open) { TutorialFlow.openedInventory = true; }
		else { TutorialFlow.openedInventory = false; }
	}

	public void RunButtonPressed()
	{
		bool running = PlayerTouchMovement.Instance.ToggleRun();
		runButton.label.text = running ? "Walk" : "Run";
	}

	public void AddToInventory(Prop prop)
	{
		if (inventory.Count < 5)
		{
			inventory.Add(prop);
			print("add");
			RedrawInventory();
		}
		else { Debug.LogWarning("Not enough space to add " + prop.name + " to inventory!"); }
	}

	public void RemoveFromInventory(Prop prop)
	{
		if (inventory.Contains(prop))
		{
			inventory.Remove(prop);
			RedrawInventory();
		}
	}

	void RedrawInventory()
	{
		foreach (Transform child in inventoryPanelContents.GetComponentInChildren<Transform>())
		{
			Destroy(child.gameObject);
		}

		int count = 0;
		foreach (Prop prop in inventory)
		{
			GameObject newButton = Instantiate(inventoryPropButtonPrefab, inventoryPanelContents);
			newButton.name = prop.propName + "Button";
			newButton.GetComponent<Button>().onClick.AddListener(() => { ShiftToInventoryProp(prop); });
			newButton.transform.GetChild(0).GetComponent<Image>().sprite = prop.icon;
			newButton.transform.GetChild(1).GetComponent<TMP_Text>().text = prop.propName;
			count++;
		}

		for (int i = 0; i < PlayerStats.InventorySize - count; i++)
		{ Instantiate(inventorySlotPrefab, inventoryPanelContents); }
	}

	void ShiftToInventoryProp(Prop prop)
	{
		if (PlayerShift.Instance.ShiftInventory(prop))
		{
			SetInventoryOpen(false);
			RemoveFromInventory(prop);
			TutorialFlow.usedInventory = true;
		}
	}

	/*public void AddSmokeBombToInventory()
	{
		if (smokeBombInventoryButton != null)
		{
			if (inventoryPropButtonPrefab == null || inventoryPanelContents == null)
			{
				return;
			}
		}
		smokeBombInventoryButton = Instantiate(inventoryPropButtonPrefab, inventoryPanelContents);
		smokeBombInventoryButton.name = "Smoke Bomb";
		smokeBombInventoryButton.transform.GetChild(1).GetComponent<TMP_Text>().text = "Smoke Bomb";
		smokeBombInventoryButton.GetComponent<Button>().onClick.AddListener(UseSmokeBomb);
	}*/

	void UseSmokeBomb()
	{
		UpgradeManager upgradeManager = FindAnyObjectByType<UpgradeManager>();

		if (upgradeManager != null)
			upgradeManager.UseSmokeBomb();
	}

	/*public void RemoveSmokeBombFromInventory()
	{
		if (smokeBombInventoryButton == null)
			return;

		Destroy(smokeBombInventoryButton);
		smokeBombInventoryButton = null;
		SetInventoryOpen(false);
	}*/


	//this is for the level display that shows what level the player is on!
    public void ShowLevel(int level)
    {
        if (levelDisplayCoroutine != null)
            StopCoroutine(levelDisplayCoroutine);

        levelDisplayCoroutine = StartCoroutine(ShowLevelCoroutine(level));
    }

    private IEnumerator ShowLevelCoroutine(int level)
    {
        levelCounterText.text = "LEVEL " + level;
        levelCounterText.gameObject.SetActive(true);

        yield return new WaitForSeconds(4f);

        levelCounterText.gameObject.SetActive(false);

        levelDisplayCoroutine = null;
    }
}