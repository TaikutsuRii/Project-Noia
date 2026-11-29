
using Unity.Jobs;
using UnityEngine;

public class SanityEnemy : MonoBehaviour
{
	[SerializeField] private PlayerSanity playerSanity;
	[SerializeField] private float detectionRange = 10f;  // slow drain while the player is inside this
	[SerializeField] private float touchRange = 1.2f;     // instant drain inside this
	[SerializeField] private bool requireLineOfSight = true;
	[SerializeField] private float eyeHeight = 1.5f;

	private Transform player;
	private bool isDraining;

	private PlayerHiding playerHiding;

	private void Start()
	{
		if (playerSanity == null)
			//playerSanity = FindFirstObjectByType<PlayerSanity>();

		if (playerSanity != null)
		{
			player = playerSanity.transform;
			playerHiding = playerSanity.GetComponent<PlayerHiding>();

		}
	}

	private void Update()
	{
		if (player == null || playerSanity.IsDead) return;

		if (playerHiding != null && playerHiding.IsHidden)
		{
			if (isDraining)
			{
				playerSanity.RemoveDrainSource();
				isDraining = false;
			}
			return;
		}

		float distance = Vector3.Distance(transform.position, player.position);

		// Instant drain on touch
		if (distance <= touchRange)
		{
			playerSanity.InstantDrain();
			return;
		}

		// Slow drain while the enemy has caught sight of the player
		bool caught = distance <= detectionRange && (!requireLineOfSight || HasLineOfSight());

		if (caught && !isDraining)
		{
			playerSanity.AddDrainSource();
			isDraining = true;
		}
		else if (!caught && isDraining)
		{
			playerSanity.RemoveDrainSource();
			isDraining = false;
		}
	}

	private bool HasLineOfSight()
	{
		Vector3 origin = transform.position + Vector3.up * eyeHeight;
		Vector3 target = player.position + Vector3.up * eyeHeight;

		if (Physics.Linecast(origin, target, out RaycastHit hit))
			return hit.transform == player || hit.transform.IsChildOf(player);

		return true;
	}

	private void OnDisable()
	{
		if (isDraining && playerSanity != null)
		{
			playerSanity.RemoveDrainSource();
			isDraining = false;
		}
	}
}
