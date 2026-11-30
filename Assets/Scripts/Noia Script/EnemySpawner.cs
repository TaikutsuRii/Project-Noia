using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private GameObject[] enemyPrefabs;
	[SerializeField] private PlayerSanity playerSanity;       // auto-found if empty
	[SerializeField] private Transform[] spawnPoints;

	[Header("Timing")]
	[SerializeField] private Vector2 intervalRange = new Vector2(18f, 22f); // random wait between spawns (~20s)
	[SerializeField] private float firstSpawnDelay = 20f;
	[SerializeField] private bool spawnOnStart = true;

	[Header("Amount")]
	[SerializeField] private Vector2Int enemiesPerSpawn = new Vector2Int(1, 2);
	[SerializeField] private int maxAlive = 8;

	[Header("Placement")]
	[SerializeField] private float minDistanceFromPlayer = 8f;
	[SerializeField] private bool avoidPlayerView = true;     // don't pop in where the player can see
	[SerializeField] private float eyeHeight = 1.5f;
	[SerializeField] private int maxAttempts = 15;
	[SerializeField] private float fallbackRadius = 30f;      // only used when no spawn points are assigned

	private readonly List<GameObject> alive = new List<GameObject>();
	private Transform player;
	private float timer;
	private bool spawning;

	private void Start()
	{
		if (playerSanity == null)
			playerSanity = FindAnyObjectByType<PlayerSanity>();
		if (playerSanity != null)
			player = playerSanity.transform;

		if (enemyPrefabs == null || enemyPrefabs.Length == 0)
			Debug.LogWarning("EnemySpawner: no enemy prefabs assigned.", this);

		timer = firstSpawnDelay;
		spawning = spawnOnStart;
	}

	private void Update()
	{
		if (!spawning || player == null) return;
		if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;
		if (playerSanity != null && playerSanity.IsDead) return;

		timer -= Time.deltaTime;
		if (timer > 0f) return;

		alive.RemoveAll(e => e == null);
		if (maxAlive > 0 && alive.Count >= maxAlive)
		{
			timer = 1f; // at the cap, check again soon
			return;
		}

		if (SpawnWave())
			timer = Random.Range(intervalRange.x, intervalRange.y);
		else
			timer = 1f; // no valid spot found, try again soon
	}

	// Spawns a random number of enemies; returns true if at least one appeared
	private bool SpawnWave()
	{
		int count = Random.Range(enemiesPerSpawn.x, enemiesPerSpawn.y + 1);
		int spawned = 0;

		for (int i = 0; i < count; i++)
		{
			if (maxAlive > 0 && alive.Count >= maxAlive) break;
			if (TrySpawn()) spawned++;
		}

		return spawned > 0;
	}

	private bool TrySpawn()
	{
		GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
		if (prefab == null) return false;

		for (int i = 0; i < maxAttempts; i++)
		{
			Vector3 candidate = PickCandidate();

			if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 3f, NavMesh.AllAreas))
				continue;

			if (Vector3.Distance(hit.position, player.position) < minDistanceFromPlayer)
				continue;

			if (avoidPlayerView && IsVisibleToPlayer(hit.position))
				continue;

			// Spawned exactly on the NavMesh, and EnemyAI uses this spot as its room center
			GameObject enemy = Instantiate(prefab, hit.position, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
			alive.Add(enemy);
			return true;
		}

		return false;
	}

	private Vector3 PickCandidate()
	{
		if (spawnPoints != null && spawnPoints.Length > 0)
			return spawnPoints[Random.Range(0, spawnPoints.Length)].position;

		Vector3 offset = Random.insideUnitSphere * fallbackRadius;
		offset.y = 0f;
		return transform.position + offset;
	}

	private bool IsVisibleToPlayer(Vector3 point)
	{
		Vector3 from = player.position + Vector3.up * eyeHeight;
		Vector3 to = point + Vector3.up * 1f;
		return !Physics.Linecast(from, to); // nothing in the way = player could see it
	}

	// ---------- Controls for later (e.g. stop spawning when the game ends) ----------

	public void StartSpawning() => spawning = true;
	public void StopSpawning() => spawning = false;

	public void DespawnAll()
	{
		foreach (GameObject e in alive)
			if (e != null) Destroy(e);
		alive.Clear();
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		if (spawnPoints != null && spawnPoints.Length > 0)
		{
			foreach (Transform t in spawnPoints)
				if (t != null) Gizmos.DrawWireSphere(t.position, 0.5f);
		}
		else
		{
			Gizmos.DrawWireSphere(transform.position, fallbackRadius);
		}
	}
}
