using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSanity : MonoBehaviour
{
	[Header("UI")]
	[SerializeField] private Image sanityFillImage;

	[Header("Settings")]
	[SerializeField] private float maxSanity = 100f;
	[SerializeField] private float slowDrainPerSecond = 5f;

	public event Action OnSanityDepleted;

	private float currentSanity;
	private int drainSources;   // how many enemies are currently "catching" the player
	private bool isDead;

	public bool IsDead => isDead;

	private void Start()
	{
		currentSanity = maxSanity;
		UpdateBar();
	}

	private void Update()
	{
		if (isDead) return;

		if (drainSources > 0)
			ChangeSanity(-slowDrainPerSecond * Time.deltaTime);
	}

	public void AddDrainSource() => drainSources++;
	public void RemoveDrainSource() => drainSources = Mathf.Max(0, drainSources - 1);

	public void InstantDrain() => ChangeSanity(-maxSanity);

	private void ChangeSanity(float amount)
	{
		currentSanity = Mathf.Clamp(currentSanity + amount, 0f, maxSanity);
		UpdateBar();

		if (currentSanity <= 0f && !isDead)
		{
			isDead = true;
			OnSanityDepleted?.Invoke();   // game over will hook into this later
			Debug.Log("Sanity depleted - player dead");
		}
	}

	private void UpdateBar()
	{
		if (sanityFillImage != null)
			sanityFillImage.fillAmount = currentSanity / maxSanity;
	}
}