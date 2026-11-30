using UnityEngine;
using UnityEngine.Events;

public class CollectibleItem : MonoBehaviour, Iinteractable
{
    public UnityEvent onCollected;

    private bool collected;

    public void Interact(GameObject interactor)
	{
		if (collected) return;
		collected = true;
		
		if (ObjectiveManager.Instance != null)
			ObjectiveManager.Instance.ItemCollected();

		onCollected?.Invoke();
		gameObject.SetActive(false);

	}

}
