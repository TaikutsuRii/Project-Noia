using UnityEngine;

[RequireComponent(typeof(PlayerStamina))]
public class PlayerInteraction : MonoBehaviour
{
	[SerializeField] float speed = 1.5f;
	[SerializeField] float sprintMultiplier = 2.5f;
	[SerializeField] float turnSpeed = 720f;     // degrees per second
	[SerializeField] float interactRange = 3f;
	[SerializeField] float interactRadius = 0.3f; // makes aiming at small switches forgiving

	PlayerStamina stamina;

	void Awake()
	{
		stamina = GetComponent<PlayerStamina>();
	}

	void Update()
	{
		float moveX = Input.GetAxis("Horizontal");
		float moveZ = Input.GetAxis("Vertical");

		Vector3 movement = Vector3.ClampMagnitude(new Vector3(moveX, 0f, moveZ), 1f);
		bool isMoving = movement.sqrMagnitude > 0.01f;
		stamina.Tick(Input.GetKey(KeyCode.LeftShift), isMoving);

		float currentSpeed = speed * (stamina.isSprinting ? sprintMultiplier : 1f);
		transform.Translate(movement * currentSpeed * Time.deltaTime, Space.World);

		// Turn toward where we're moving so transform.forward points at what we approach
		if (isMoving)
		{
			Quaternion target = Quaternion.LookRotation(movement);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
		}

		InteractObjects();
	}

	void InteractObjects()
	{
		Ray ray = new Ray(transform.position, transform.forward);
		if (Physics.SphereCast(ray, interactRadius, out RaycastHit hitInfo, interactRange))
		{
			Iinteractable interactableObj = hitInfo.collider.GetComponent<Iinteractable>();
			if (interactableObj != null && Input.GetKeyDown(KeyCode.E))
			{
				interactableObj.Interact(gameObject);
			}
		}
	}
}