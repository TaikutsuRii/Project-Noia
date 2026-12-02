using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
	[Header("UI")]
	[Tooltip("Full-screen panel with a CanvasGroup (dim background + the window). Starts inactive.")]
	[SerializeField] private CanvasGroup pauseGroup;
	[Tooltip("Optional: the box holding the buttons. It pops in with a little scale animation.")]
	[SerializeField] private RectTransform window;
	[SerializeField] private Button continueButton;
	[SerializeField] private Button mainMenuButton;

	[Header("Settings")]
	[SerializeField] private KeyCode pauseKey = KeyCode.Escape;
	[SerializeField] private string mainMenuSceneName = "MainMenu";
	[SerializeField] private float fadeTime = 0.25f;
	[SerializeField] private float popScaleFrom = 0.85f;
	[SerializeField] private bool pauseAudio = true;

	private bool isPaused;
	private Tween fadeTween;
	private Tween scaleTween;

	public bool IsPaused => isPaused;

	private void Awake()
	{
		if (pauseGroup != null) pauseGroup.gameObject.SetActive(false);

		if (continueButton != null) continueButton.onClick.AddListener(Resume);
		if (mainMenuButton != null) mainMenuButton.onClick.AddListener(GoToMainMenu);
	}

	private void Update()
	{
		if (!Input.GetKeyDown(pauseKey)) return;

		// No pausing once an ending screen is showing
		if (GameEndManager.Instance != null && GameEndManager.Instance.HasEnded) return;

		if (isPaused) Resume();
		else Pause();
	}

	public void Pause()
	{
		if (isPaused || pauseGroup == null) return;
		isPaused = true;

		Time.timeScale = 0f;
		if (pauseAudio) AudioListener.pause = true;

		KillTweens();

		pauseGroup.gameObject.SetActive(true);
		pauseGroup.alpha = 0f;
		pauseGroup.interactable = false;
		pauseGroup.blocksRaycasts = true;

		// SetUpdate(true) = run on unscaled time, otherwise the tweens freeze with timeScale 0
		fadeTween = pauseGroup.DOFade(1f, fadeTime)
			.SetUpdate(true)
			.OnComplete(() => pauseGroup.interactable = true);

		if (window != null)
		{
			window.localScale = Vector3.one * popScaleFrom;
			scaleTween = window.DOScale(1f, fadeTime)
				.SetEase(Ease.OutBack)
				.SetUpdate(true);
		}
	}

	public void Resume()
	{
		if (!isPaused || pauseGroup == null) return;
		isPaused = false;

		// The game continues right away, the panel fades out on top of it
		Time.timeScale = 1f;
		AudioListener.pause = false;

		KillTweens();

		pauseGroup.interactable = false;
		fadeTween = pauseGroup.DOFade(0f, fadeTime)
			.SetUpdate(true)
			.OnComplete(() => pauseGroup.gameObject.SetActive(false));
	}

	public void GoToMainMenu()
	{
		Time.timeScale = 1f;
		AudioListener.pause = false;
		KillTweens();
		SceneManager.LoadScene(mainMenuSceneName);
	}

	private void KillTweens()
	{
		fadeTween?.Kill();
		scaleTween?.Kill();
	}

	private void OnDestroy()
	{
		KillTweens();

		// Safety: never leave the next scene frozen
		Time.timeScale = 1f;
		AudioListener.pause = false;
	}
}
