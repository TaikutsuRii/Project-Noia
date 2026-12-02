using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonFeedback : MonoBehaviour,
	IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	[SerializeField] private float hoverScale = 1.08f;
	[SerializeField] private float pressScale = 0.94f;
	[SerializeField] private TMP_Text label;                 // optional
	[SerializeField] private Color hoverColor = new Color(0.56f, 0.11f, 0.11f);

	private Button button;
	private Vector3 baseScale;
	private Color baseColor;
	private bool hovered;
	private Tween scaleTween, colorTween;

	private void Awake()
	{
		button = GetComponent<Button>();
		baseScale = transform.localScale;
		if (label != null) baseColor = label.color;
	}

	private void OnDisable()
	{
		scaleTween?.Kill();
		colorTween?.Kill();
		hovered = false;
		transform.localScale = baseScale;
		if (label != null) label.color = baseColor;
	}

	public void OnPointerEnter(PointerEventData e)
	{
		if (!button.interactable) return;
		hovered = true;
		ScaleTo(hoverScale, 0.15f, Ease.OutBack);
		ColorTo(hoverColor);
	}

	public void OnPointerExit(PointerEventData e)
	{
		hovered = false;
		ScaleTo(1f, 0.15f, Ease.OutQuad);
		ColorTo(baseColor);
	}

	public void OnPointerDown(PointerEventData e)
	{
		if (!button.interactable) return;
		ScaleTo(pressScale, 0.07f, Ease.OutQuad);
	}

	public void OnPointerUp(PointerEventData e)
	{
		if (!button.interactable) return;
		ScaleTo(hovered ? hoverScale : 1f, 0.12f, Ease.OutBack);
	}

	private void ScaleTo(float mult, float time, Ease ease)
	{
		scaleTween?.Kill();
		scaleTween = transform.DOScale(baseScale * mult, time)
			.SetEase(ease).SetUpdate(true).SetLink(gameObject);
	}

	private void ColorTo(Color c)
	{
		if (label == null) return;
		colorTween?.Kill();
		colorTween = label.DOColor(c, 0.15f).SetUpdate(true).SetLink(gameObject);
	}
}