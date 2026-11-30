using System.Collections;
using TMPro;
using UnityEngine;

// Needs a Collider on this same GameObject, like the other interactables.
public class Bed : MonoBehaviour, Iinteractable
{
	[Header("Hint when items are missing")]
	[SerializeField] private TMP_Text hintText;   // optional
	[SerializeField] private string notReadyMessage = "I can't sleep yet... {0} more to find.";
	[SerializeField] private float hintDuration = 2f;

	private Coroutine hintRoutine;

	private void Start()
	{
		if (hintText != null) hintText.gameObject.SetActive(false);
	}

	public void Interact(GameObject interactor)
	{
		ObjectiveManager objective = ObjectiveManager.Instance;

		if (objective != null && !objective.AllCollected)
		{
			ShowHint(objective.Required - objective.Collected);
			return;
		}

		if (GameEndManager.Instance != null)
			GameEndManager.Instance.Win();
	}

	private void ShowHint(int remaining)
	{
		if (hintText == null) return;

		hintText.text = string.Format(notReadyMessage, remaining);
		hintText.gameObject.SetActive(true);

		if (hintRoutine != null) StopCoroutine(hintRoutine);
		hintRoutine = StartCoroutine(HideHintAfterDelay());
	}

	private IEnumerator HideHintAfterDelay()
	{
		yield return new WaitForSeconds(hintDuration);
		hintText.gameObject.SetActive(false);
		hintRoutine = null;
	}
}
