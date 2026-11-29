using UnityEngine;

public class HidingSpot : MonoBehaviour, Iinteractable
{
	[Tooltip("Empty child in front of the closet. The player appears here when leaving.")]
	[SerializeField] private Transform exitPoint;

	[Tooltip("Optional empty child inside the closet. The player snaps here while hiding.")]
	[SerializeField] private Transform hidePoint;

	public Vector3 ExitPosition => exitPoint != null ? exitPoint.position : transform.position + transform.forward * 1.5f;
	public Quaternion ExitRotation => exitPoint != null ? exitPoint.rotation : Quaternion.LookRotation(transform.forward);
	public Transform HidePoint => hidePoint;

	public void Interact(GameObject interactor)
	{
		PlayerHiding hiding = interactor.GetComponent<PlayerHiding>();
		if (hiding == null || hiding.IsHidden) return;

		hiding.EnterHiding(this);
	}
}