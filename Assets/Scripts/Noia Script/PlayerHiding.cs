using UnityEngine;

public class PlayerHiding : MonoBehaviour
{
	[SerializeField] private PlayerInteraction movementScript;
	[SerializeField] private KeyCode exitKey = KeyCode.E;
	[SerializeField] private float exitDelay = 0.3f;

	private Collider[] colliders;
	private Renderer[] renderers;
	private HidingSpot currentSpot;
	private float hideTime;

	public bool IsHidden { get; private set; }

	private void Awake()
	{
		colliders = GetComponentsInChildren<Collider>();
		renderers = GetComponentsInChildren<Renderer>();

		if (movementScript == null)
			movementScript = GetComponent<PlayerInteraction>();
	}

	private void Update()
	{
		if (!IsHidden) return;

		if (Input.GetKeyDown(exitKey) && Time.time - hideTime > exitDelay)
			ExitHiding();
	}

	public void EnterHiding(HidingSpot spot)
	{
		if (IsHidden) return;

		IsHidden = true;
		currentSpot = spot;
		hideTime = Time.time;

		SetVisible(false);
		SetColliders(false);
		movementScript.enabled = false;

		if (spot.HidePoint != null)
			transform.SetPositionAndRotation(spot.HidePoint.position, spot.HidePoint.rotation);
	}

	public void ExitHiding()
	{
		if (!IsHidden) return;

		transform.SetPositionAndRotation(currentSpot.ExitPosition, currentSpot.ExitRotation);

		SetColliders(true);
		SetVisible(true);
		movementScript.enabled = true;

		IsHidden = false;
		currentSpot = null;
	}

	private void SetVisible(bool state)
	{
		foreach (var r in renderers)
			r.enabled = state;
	}

	private void SetColliders(bool state)
	{
		foreach (var c in colliders)
			c.enabled = state;
	}
}