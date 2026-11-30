using System;
using UnityEngine;
using DG.Tweening;

public class Door : MonoBehaviour, Iinteractable
{
	[SerializeField] private Door linkedDoor;
	[SerializeField] private Transform arrivePoint;       // in front of THIS door, where things appear when exiting here
	[SerializeField] private Transform roomCameraPoint;   // camera spot for the room THIS door is in
	[SerializeField] private float fadeTime = 0.25f;
	[SerializeField] private Transform roomCenter; 

	// Enemies subscribe to this to follow the player through
	public static event Action<Door> OnPlayerUsedDoor;

	private static bool isTransitioning;

	public Door LinkedDoor => linkedDoor;
	public Transform ArrivePoint => arrivePoint;
	public Transform RoomCameraPoint => roomCameraPoint;
	public Vector3 RoomCenter => roomCenter != null ? roomCenter.position : arrivePoint.position;

	public void Interact(GameObject interactor)
	{
		if (isTransitioning || linkedDoor == null) return;

		PlayerHiding hiding = interactor.GetComponent<PlayerHiding>();
		if (hiding != null && hiding.IsHidden) return;

		// No fader in the scene? Just teleport instantly.
		if (ScreenFader.Instance == null)
		{
			Teleport(interactor);
			return;
		}

		PlayerInteraction movement = interactor.GetComponent<PlayerInteraction>();
		isTransitioning = true;
		if (movement != null) movement.enabled = false;

		Sequence seq = DOTween.Sequence();
		seq.Append(ScreenFader.Instance.FadeTo(1f, fadeTime));
		seq.AppendCallback(() => Teleport(interactor));
		seq.AppendInterval(0.1f);
		seq.Append(ScreenFader.Instance.FadeTo(0f, fadeTime));
		seq.OnComplete(() =>
		{
			if (movement != null) movement.enabled = true;
			isTransitioning = false;
		});
	}

	private void Teleport(GameObject player)
	{
		player.transform.SetPositionAndRotation(linkedDoor.ArrivePoint.position, linkedDoor.ArrivePoint.rotation);

		Transform cam = linkedDoor.RoomCameraPoint;
		Camera.main.transform.SetPositionAndRotation(cam.position, cam.rotation);

		OnPlayerUsedDoor?.Invoke(this);
	}
}