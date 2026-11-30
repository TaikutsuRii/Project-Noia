using System;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private PlayerSanity playerSanity; // auto-found if empty
	[SerializeField] private TMP_Text timerText;        // optional UI

	[Header("Timer")]
	[SerializeField] private float startTime = 300f;    // seconds, adjust in the Inspector
	[SerializeField] private bool startOnAwake = true;

	[Header("When it hits zero")]
	[SerializeField] private bool instantDrain = false;

	[Header("UI")]
	[SerializeField] private float lowTimeThreshold = 30f;
	[SerializeField] private Color normalColor = Color.white;
	[SerializeField] private Color lowTimeColor = Color.red;

	public event Action OnTimerExpired;

	private float remaining;
	private bool running;
	private bool expired;
	private bool isDraining;

	public float Remaining => remaining;
	public bool IsExpired => expired;

	private void Start()
	{
		if (playerSanity == null)
			playerSanity = FindAnyObjectByType<PlayerSanity>();

		remaining = startTime;
		running = startOnAwake;
		UpdateUI();
	}

	private void Update()
	{
		if (!running || expired) return;
		if (playerSanity != null && playerSanity.IsDead) return;

		remaining -= Time.deltaTime;
		if (remaining <= 0f)
		{
			remaining = 0f;
			Expire();
		}

		UpdateUI();
	}

	private void Expire()
	{
		expired = true;
		running = false;

		if (playerSanity != null)
		{
			if (instantDrain)
			{
				playerSanity.InstantDrain();
			}
			else
			{
				playerSanity.AddDrainSource();
				isDraining = true;
			}
		}

		OnTimerExpired?.Invoke();
	}

	// ---------- Controls ----------

	public void StartTimer() => running = true;
	public void PauseTimer() => running = false;

	/// <summary>Call this when the player wins so the drain stops.</summary>
	public void StopTimer()
	{
		running = false;
		SetDraining(false);
	}

	public void ResetTimer(float? newTime = null)
	{
		SetDraining(false);
		remaining = newTime ?? startTime;
		expired = false;
		UpdateUI();
	}

	public void AddTime(float seconds)
	{
		remaining += seconds;
		UpdateUI();
	}

	// ---------- Helpers ----------

	private void SetDraining(bool value)
	{
		if (playerSanity == null || value == isDraining) return;

		if (value) playerSanity.AddDrainSource();
		else playerSanity.RemoveDrainSource();

		isDraining = value;
	}

	private void UpdateUI()
	{
		if (timerText == null) return;

		int total = Mathf.CeilToInt(remaining);
		timerText.text = $"{total / 60:00}:{total % 60:00}";
		timerText.color = remaining <= lowTimeThreshold ? lowTimeColor : normalColor;
	}

	private void OnDisable()
	{
		SetDraining(false);
	}
}
