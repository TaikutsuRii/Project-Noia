using System;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PanelAnimator : MonoBehaviour
{
	[SerializeField] private float duration = 0.3f;
	[SerializeField] private Vector2 slideOffset = new Vector2(0f, -40f);
	[SerializeField] private float hiddenScale = 0.92f;

	private CanvasGroup group;
	private RectTransform rt;
	private Vector2 shownPos;
	private bool initialized;
	private Sequence seq;

	private void Init()
	{
		if (initialized) return;
		group = GetComponent<CanvasGroup>();
		rt = (RectTransform)transform;
		shownPos = rt.anchoredPosition;
		initialized = true;
	}

	public void Show(Action onDone = null)
	{
		Init();
		seq?.Kill();
		gameObject.SetActive(true);

		group.alpha = 0f;
		group.interactable = false;
		group.blocksRaycasts = true;
		rt.anchoredPosition = shownPos + slideOffset;
		rt.localScale = Vector3.one * hiddenScale;

		seq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
			.Append(group.DOFade(1f, duration))
			.Join(rt.DOAnchorPos(shownPos, duration).SetEase(Ease.OutCubic))
			.Join(rt.DOScale(1f, duration).SetEase(Ease.OutBack))
			.OnComplete(() =>
			{
				group.interactable = true;
				onDone?.Invoke();
			});
	}

	public void Hide(Action onDone = null)
	{
		Init();
		if (!gameObject.activeInHierarchy) { onDone?.Invoke(); return; }

		seq?.Kill();
		group.interactable = false;

		seq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
			.Append(group.DOFade(0f, duration * 0.7f))
			.Join(rt.DOAnchorPos(shownPos + slideOffset * 0.5f, duration * 0.7f).SetEase(Ease.InCubic))
			.Join(rt.DOScale(hiddenScale, duration * 0.7f).SetEase(Ease.InCubic))
			.OnComplete(() =>
			{
				gameObject.SetActive(false);
				rt.anchoredPosition = shownPos;   // reset so the panel is clean next time
				rt.localScale = Vector3.one;
				group.alpha = 1f;
				onDone?.Invoke();
			});
	}
}