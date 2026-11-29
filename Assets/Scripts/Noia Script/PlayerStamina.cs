using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] float maxStamina = 100f; //Max Stamina Value
	[SerializeField] float staminaDrainRate = 20f; //Stamina Drain
	[SerializeField] float staminaRegenRate = 10f; //Stamina Regen
	[SerializeField] float regenDelay = 1f; //Delay before regen
	[SerializeField] float resumeThreshold = 15f; //Must regen this much after hitting 0 to sprint again

	[Header("UI")]
	[SerializeField] Image staminaBar;

	float current;
	float regenTimer;
	bool exhausted;

	public bool isSprinting { get; private set; }

	void Start()
	{
		current = maxStamina;
		UpdateUI();
	}

	public void Tick(bool sprintHeld, bool isMoving)
	{
		isSprinting = sprintHeld && isMoving && !exhausted && current > 0f;

		if (isSprinting)
		{
			current -= staminaDrainRate * Time.deltaTime;
			regenTimer = regenDelay;

			if (current <= 0f)
			{
				current = 0f;
				exhausted = true;
				isSprinting = false;

			}
		}
		else
		{
			if (regenTimer > 0f)
				regenTimer -= Time.deltaTime;
			else
				current = Mathf.Min(current + staminaRegenRate * Time.deltaTime, maxStamina);

			if (exhausted && current >= resumeThreshold)
				exhausted = false;
		}

		UpdateUI();
	}

	void UpdateUI()
	{ 
		if (staminaBar != null)
		{
			staminaBar.fillAmount = current / maxStamina;
		}
	}

}
