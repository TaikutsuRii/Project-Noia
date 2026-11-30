using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
	private enum State { Wandering, Chasing, Leaving, Following }

	[Header("References")]
	[SerializeField] private PlayerSanity playerSanity; // auto-found if empty
	[SerializeField] private Transform eyes;            // optional head-height child

	[Header("Wandering")]
	[SerializeField] private float wanderDuration = 8f;
	[SerializeField] private float wanderRadius = 4f;
	[SerializeField] private Vector2 pauseRange = new Vector2(0.5f, 2f);
	[SerializeField] private float wanderSpeed = 1.5f;

	[Header("Detection")]
	[SerializeField] private float sightRange = 10f;
	[SerializeField, Range(10f, 180f)] private float sightAngle = 180f; // 180 = sees all around, like SanityEnemy did
	[SerializeField] private bool requireLineOfSight = true;
	[SerializeField] private float aimHeight = 1f;       // height on the player the sight line aims at
	[SerializeField] private float loseSightTime = 3f;

	[Header("Chasing")]
	[SerializeField] private float chaseSpeed = 3.5f;
	[SerializeField] private float touchRange = 1.2f;

	[Header("Doors")]
	[SerializeField] private float followDelay = 3f;
	[SerializeField] private float roomRadius = 20f;
	[SerializeField] private float minSpawnDistance = 4f;
	[SerializeField] private float spawnSearchRadius = 8f;

	private NavMeshAgent agent;
	private Transform player;
	private PlayerHiding playerHiding;

	private State state;
	private Vector3 roomCenter;
	private float wanderTimer;
	private float pauseTimer;
	private float lostSightTimer;
	private bool waiting;
	private bool isDraining;

	// Door bookkeeping
	private Door followDoor;   // door the player used (Following)
	private Door leaveDoor;    // door we are walking to (Leaving)
	private Door returnDoor;   // door back to the previous room, used by the next Leaving
	private float followTimer;
	private float doorTimeout;
	private float leaveTimer;

	private void Awake()
	{
		agent = GetComponent<NavMeshAgent>();
		if (eyes == null) eyes = transform;
		roomCenter = transform.position;
	}

	private void OnEnable()
	{
		Door.OnPlayerUsedDoor += HandlePlayerUsedDoor;
	}

	private void Start()
	{
		if (playerSanity == null)
			playerSanity = FindAnyObjectByType<PlayerSanity>();

		if (playerSanity != null)
		{
			player = playerSanity.transform;
			playerHiding = playerSanity.GetComponent<PlayerHiding>();
		}

		StartWandering();
	}

	private void Update()
	{
		if (player == null) return;

		if (playerSanity.IsDead)
		{
			SetDraining(false);
			if (agent.isOnNavMesh) agent.isStopped = true;
			return;
		}

		switch (state)
		{
			case State.Wandering: UpdateWandering(); break;
			case State.Chasing: UpdateChasing(); break;
			case State.Leaving: UpdateLeaving(); break;
			case State.Following: UpdateFollowing(); break;
		}
	}

	// ---------- Wandering ----------

	private void StartWandering()
	{
		state = State.Wandering;
		SetDraining(false);
		agent.speed = wanderSpeed;
		wanderTimer = wanderDuration;
		waiting = false;
		PickWanderPoint();
	}

	private void UpdateWandering()
	{
		if (CanSeePlayer())
		{
			StartChasing();
			return;
		}

		wanderTimer -= Time.deltaTime;
		if (wanderTimer <= 0f)
		{
			StartLeaving();
			return;
		}

		if (waiting)
		{
			pauseTimer -= Time.deltaTime;
			if (pauseTimer <= 0f)
			{
				waiting = false;
				PickWanderPoint();
			}
		}
		else if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
		{
			waiting = true;
			pauseTimer = Random.Range(pauseRange.x, pauseRange.y);
		}
	}

	private void PickWanderPoint()
	{
		Vector3 random = roomCenter + Random.insideUnitSphere * wanderRadius;
		if (NavMesh.SamplePosition(random, out NavMeshHit hit, 2f, NavMesh.AllAreas))
			agent.SetDestination(hit.position);
	}

	// ---------- Chasing ----------

	private void StartChasing()
	{
		state = State.Chasing;
		agent.speed = chaseSpeed;
		lostSightTimer = 0f;
		SetDraining(true); // slow sanity drain while the enemy has caught sight of the player
	}

	private void UpdateChasing()
	{
		if (IsPlayerHidden())
		{
			StartWandering(); // hiding breaks the chase and stops the drain
			return;
		}

		if (CanSeePlayer()) lostSightTimer = 0f;
		else lostSightTimer += Time.deltaTime;

		if (lostSightTimer >= loseSightTime)
		{
			StartWandering();
			return;
		}

		agent.SetDestination(player.position);

		if (Vector3.Distance(transform.position, player.position) <= touchRange)
		{
			playerSanity.InstantDrain(); // PlayerSanity.IsDead then stops the AI next frame
		}
	}

	// ---------- Following (player left through a door while we were chasing) ----------

	private void HandlePlayerUsedDoor(Door usedDoor)
	{
		if (state != State.Chasing || usedDoor.LinkedDoor == null) return;
		if (Vector3.Distance(transform.position, usedDoor.transform.position) > roomRadius) return;

		StartFollowing(usedDoor);
	}

	private void StartFollowing(Door usedDoor)
	{
		state = State.Following;
		SetDraining(false); // the player is gone, so no more drain from this enemy

		followDoor = usedDoor;
		followTimer = followDelay;
		doorTimeout = 5f; // extra time allowed to reach the door once the delay is over

		agent.speed = chaseSpeed;
		agent.isStopped = false;
		agent.SetDestination(usedDoor.ArrivePoint.position);
	}

	private void UpdateFollowing()
	{
		followTimer -= Time.deltaTime;
		if (followTimer > 0f) return;

		// Delay is over, but make sure it actually reached the door first
		doorTimeout -= Time.deltaTime;
		if (!HasArrived() && doorTimeout > 0f) return;

		Door otherDoor = followDoor.LinkedDoor;
		followDoor = null;
		returnDoor = otherDoor;   // after wandering here, head back through this door

		EnterRoomThrough(otherDoor);
	}

	// ---------- Leaving ----------

	private void StartLeaving()
	{
		SetDraining(false);

		leaveDoor = PickLeaveDoor();
		if (leaveDoor == null)
		{
			StartWandering(); // no door in this room, keep wandering
			return;
		}

		state = State.Leaving;
		leaveTimer = 15f;
		agent.speed = wanderSpeed;
		agent.isStopped = false;
		agent.SetDestination(leaveDoor.ArrivePoint.position);
	}

	private void UpdateLeaving()
	{
		if (CanSeePlayer())
		{
			leaveDoor = null;
			StartChasing();
			return;
		}

		leaveTimer -= Time.deltaTime;
		if (leaveTimer <= 0f)
		{
			leaveDoor = null;
			StartWandering();
			return;
		}

		if (HasArrived())
		{
			Door destination = leaveDoor.LinkedDoor;
			leaveDoor = null;
			EnterRoomThrough(destination);
		}
	}

	// The door to leave through: the way back if we just followed the player, otherwise a random door in this room
	private Door PickLeaveDoor()
	{
		if (returnDoor != null)
		{
			Door back = returnDoor;
			returnDoor = null;
			return back;
		}

		List<Door> doorsInRoom = new List<Door>();
		foreach (Door d in FindObjectsByType<Door>(FindObjectsSortMode.None))
		{
			if (d.LinkedDoor != null && Vector3.Distance(d.transform.position, roomCenter) <= roomRadius)
				doorsInRoom.Add(d);
		}

		if (doorsInRoom.Count == 0) return null;
		return doorsInRoom[Random.Range(0, doorsInRoom.Count)];
	}

	// Appear at the given door (the one we are coming OUT of) and start wandering that room
	private void EnterRoomThrough(Door door)
	{
		WarpTo(FindSpawnPoint(door.ArrivePoint.position));
		SetRoom(door.RoomCenter);
	}

	/// <summary>Call this when the enemy enters a new room.</summary>
	public void SetRoom(Vector3 newRoomCenter)
	{
		roomCenter = newRoomCenter;
		StartWandering();
	}

	// ---------- Door helpers ----------

	private bool HasArrived()
	{
		return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f;
	}

	private void WarpTo(Vector3 position)
	{
		if (NavMesh.SamplePosition(position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
			position = hit.position;

		agent.Warp(position);
		agent.ResetPath();
	}

	// Prefer the door itself, but never on top of the player
	private Vector3 FindSpawnPoint(Vector3 doorArrive)
	{
		for (int i = 0; i < 12; i++)
		{
			Vector3 candidate = doorArrive;
			if (i > 0)
			{
				candidate += Random.insideUnitSphere * spawnSearchRadius;
				candidate.y = doorArrive.y;
			}

			if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas) &&
				Vector3.Distance(hit.position, player.position) >= minSpawnDistance)
				return hit.position;
		}
		return doorArrive;
	}

	// ---------- Detection ----------

	private bool IsPlayerHidden() => playerHiding != null && playerHiding.IsHidden;

	private bool CanSeePlayer()
	{
		if (IsPlayerHidden()) return false;

		Vector3 target = player.position + Vector3.up * aimHeight;
		Vector3 toPlayer = target - eyes.position;

		if (toPlayer.magnitude > sightRange) return false;
		if (Vector3.Angle(eyes.forward, toPlayer) > sightAngle) return false;

		if (requireLineOfSight &&
			Physics.Linecast(eyes.position, target, out RaycastHit hit))
		{
			return hit.transform == player || hit.transform.IsChildOf(player);
		}

		return true;
	}

	// ---------- Sanity drain bookkeeping ----------

	// Keeps AddDrainSource/RemoveDrainSource balanced, same idea as SanityEnemy.
	private void SetDraining(bool value)
	{
		if (playerSanity == null || value == isDraining) return;

		if (value) playerSanity.AddDrainSource();
		else playerSanity.RemoveDrainSource();

		isDraining = value;
	}

	private void OnDisable()
	{
		Door.OnPlayerUsedDoor -= HandlePlayerUsedDoor;
		SetDraining(false);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(Application.isPlaying ? roomCenter : transform.position, wanderRadius);
	}

	public bool IsChasing => state == State.Chasing;
	public Vector3 RoomCenter => roomCenter;

	public void OnTeleported()
	{
		if (state == State.Wandering)
		{
			waiting = false;
			PickWanderPoint();
		}
	}
}