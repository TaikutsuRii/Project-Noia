using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }
    private CanvasGroup group;

    private void Awake()
    { 
        Instance = this;
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
	}

    public Tween FadeTo(float alpha, float duration) =>
    group.DOFade(alpha, duration);

}
