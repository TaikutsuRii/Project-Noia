using UnityEngine;

[RequireComponent(typeof(PlayerStamina))]
public class PlayerInteraction : MonoBehaviour
{
	[SerializeField] float speed = 1.5f;
	[SerializeField] float sprintMultiplier = 2.5f;
	[SerializeField] float interactRange = 3f;

	PlayerStamina stamina;

	void Awake()
	{
		stamina = GetComponent<PlayerStamina>();
	}

	void Update()
	{
		float moveX = Input.GetAxis("Horizontal");
		float moveZ = Input.GetAxis("Vertical");

		// Clamp so diagonals aren't faster than straight movement
		Vector3 movement = Vector3.ClampMagnitude(new Vector3(moveX, 0f, moveZ), 1f);

		// GetAxis smooths to zero slowly, so use a small threshold instead of > 0
		bool isMoving = movement.sqrMagnitude > 0.01f;
		stamina.Tick(Input.GetKey(KeyCode.LeftShift), isMoving);

		float currentSpeed = speed * (stamina.isSprinting ? sprintMultiplier : 1f);
		transform.Translate(movement * currentSpeed * Time.deltaTime, Space.World);

		InteractObjects();
	}

	void InteractObjects()
	{
		Ray ray = new Ray(transform.position, transform.forward);
		if (Physics.Raycast(ray, out RaycastHit hitInfo, interactRange))
		{
			Iinteractable interactableObj = hitInfo.collider.GetComponent<Iinteractable>();
			if (interactableObj != null && Input.GetKeyDown(KeyCode.E))
			{
				interactableObj.Interact(gameObject);
			}
		}
	}
}