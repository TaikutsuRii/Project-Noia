using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent), typeof(EnemyAI))]
public class EnemyTeleport : MonoBehaviour
{
	[Header("Timing")]
	[SerializeField] private Vector2 intervalRange = new Vector2(6f, 12f); // random wait between teleports
	[SerializeField] private bool teleportWhileChasing = false;

	[Header("Destination")]
	[SerializeField] private float teleportRadius = 4.5f;       // area around the room center
	[SerializeField] private float minDistanceFromPlayer = 4f;  // never closer than this
	[SerializeField] private bool avoidPlayerView = true;       // don't pop in where the player can see
	[SerializeField] private float eyeHeight = 1.5f;
	[SerializeField] private int maxAttempts = 15;

	public UnityEvent onTeleport; // hook a sound, flicker, or particle here

	private NavMeshAgent agent;
	private EnemyAI ai;
	private Transform player;
	private float timer;

	private void Awake()
	{
		agent = GetComponent<NavMeshAgent>();
		ai = GetComponent<EnemyAI>();
	}

	private void Start()
	{
		PlayerSanity sanity = FindAnyObjectByType<PlayerSanity>();
		if (sanity != null) player = sanity.transform;
		ResetTimer();
	}

	private void Update()
	{
		if (player == null) return;

		if (ai.IsChasing && !teleportWhileChasing) return;

		timer -= Time.deltaTime;
		if (timer > 0f) return;

		if (!TryTeleport())
			timer = 1f; // no valid spot found, try again soon
		else
			ResetTimer();
	}

	private bool TryTeleport()
	{
		for (int i = 0; i < maxAttempts; i++)
		{
			Vector3 random = ai.RoomCenter + Random.insideUnitSphere * teleportRadius;

			if (!NavMesh.SamplePosition(random, out NavMeshHit hit, 2f, NavMesh.AllAreas))
				continue;

			if (Vector3.Distance(hit.position, player.position) < minDistanceFromPlayer)
				continue;

			if (avoidPlayerView && IsVisibleToPlayer(hit.position))
				continue;

			agent.Warp(hit.position);
			ai.OnTeleported();
			onTeleport?.Invoke();
			return true;
		}

		return false;
	}

	private bool IsVisibleToPlayer(Vector3 point)
	{
		Vector3 from = player.position + Vector3.up * eyeHeight;
		Vector3 to = point + Vector3.up * 1f;
		return !Physics.Linecast(from, to); // nothing in the way = player could see it
	}

	private void ResetTimer()
	{
		timer = Random.Range(intervalRange.x, intervalRange.y);
	}
}