using DG.Tweening;
using TMPro;
using UnityEngine;

public class ObjectiveCounterFX : MonoBehaviour
{
	[SerializeField] private TMP_Text counterText;
	[SerializeField] private Color flashColor = new Color(0.56f, 0.11f, 0.11f);

	private void Start()
	{
		if (ObjectiveManager.Instance != null)
			ObjectiveManager.Instance.OnItemCollected += OnCollected;
	}

	private void OnDestroy()
	{
		if (ObjectiveManager.Instance != null)
			ObjectiveManager.Instance.OnItemCollected -= OnCollected;
	}

	private void OnCollected(int collected, int required)
	{
		counterText.rectTransform.DOKill(true);   // finish any previous punch so scale resets
		counterText.rectTransform.DOPunchScale(Vector3.one * 0.3f, 0.35f, 6, 0.5f).SetLink(gameObject);

		counterText.DOKill();
		counterText.DOColor(flashColor, 0.12f).SetLoops(2, LoopType.Yoyo).SetLink(gameObject);
	}
}