using System;
using TMPro;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
	public static ObjectiveManager Instance { get; private set; }

	[Header("Objective")]
	[SerializeField] private int itemsRequired = 5;
	[SerializeField] private bool randomizeActiveItems = true;

	[Header("UI")]
	[SerializeField] private TMP_Text counterText;     // optional
	[SerializeField] private string counterFormat = "Items: {0}/{1}";

	public event Action<int, int> OnItemCollected;     // collected, required
	public event Action OnAllItemsCollected;

	private int collected;

	public int Collected => collected;
	public int Required => itemsRequired;
	public bool AllCollected => collected >= itemsRequired;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		SetupItems();
		UpdateUI();
	}

	private void SetupItems()
	{
		CollectibleItem[] items = FindObjectsByType<CollectibleItem>(FindObjectsSortMode.None);

		if (items.Length < itemsRequired)
		{
			Debug.LogWarning($"ObjectiveManager: {itemsRequired} items required but only {items.Length} placed in the scene. Lowering the requirement.", this);
			itemsRequired = items.Length;
			return;
		}

		if (!randomizeActiveItems || items.Length == itemsRequired) return;

		// Shuffle, keep the first itemsRequired active, hide the rest
		for (int i = items.Length - 1; i > 0; i--)
		{
			int j = UnityEngine.Random.Range(0, i + 1);
			(items[i], items[j]) = (items[j], items[i]);
		}

		for (int i = itemsRequired; i < items.Length; i++)
			items[i].gameObject.SetActive(false);
	}

	public void ItemCollected()
	{
		if (AllCollected) return;

		collected++;
		UpdateUI();
		OnItemCollected?.Invoke(collected, itemsRequired);

		if (AllCollected)
			OnAllItemsCollected?.Invoke(); // the bed ending will hook into this
	}

	private void UpdateUI()
	{
		if (counterText != null)
			counterText.text = string.Format(counterFormat, collected, itemsRequired);
	}

	private void OnDestroy()
	{
		if (Instance == this) Instance = null;
	}
}
