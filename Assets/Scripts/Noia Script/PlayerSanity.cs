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
	[SerializeField] private float regenPerSecond = 3f;
	[SerializeField] private float regenDelay = 2f; // pause after the last drain before regen starts

	private float regenTimer;

	public event Action OnSanityDepleted;

	private float currentSanity;
	private int drainSources;   // how many enemies are currently "catching" the player
	private bool isDead;

	public bool IsDead => isDead;

	private PlayerHiding playerHiding;

	private void Start()
	{
		currentSanity = maxSanity;
		regenTimer = regenDelay;
		UpdateBar();
	}

	private void Update()
	{
		if (isDead) return;

		if (drainSources > 0)
		{
			regenTimer = regenDelay; // restart the delay while being drained
			ChangeSanity(-slowDrainPerSecond * Time.deltaTime);
		}
		else if (currentSanity < maxSanity)
		{
			regenTimer -= Time.deltaTime;
			if (regenTimer <= 0f)
				ChangeSanity(regenPerSecond * Time.deltaTime);
		}

		if (drainSources == 0 && (playerHiding == null || !playerHiding.IsHidden))
		{
			ChangeSanity(regenPerSecond * Time.deltaTime);
		}	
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

	private void Awake()
	{
		playerHiding = GetComponent<PlayerHiding>();
	}
}

