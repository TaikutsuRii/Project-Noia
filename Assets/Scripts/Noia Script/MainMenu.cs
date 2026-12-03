using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	[Header("Scenes")]
	[SerializeField] private string gameSceneName = "Game";

	[Header("Panels")]
	[SerializeField] private GameObject mainPanel;
	[SerializeField] private GameObject settingsPanel;
	[SerializeField] private GameObject creditsPanel;

	[Header("Main buttons")]
	[SerializeField] private Button playButton;
	[SerializeField] private Button settingsButton;
	[SerializeField] private Button creditsButton;
	[SerializeField] private Button quitButton;

	[Header("Settings")]
	[SerializeField] private TMP_Dropdown resolutionDropdown;
	[SerializeField] private Button backButton;

	[Header("Credits")]
	[SerializeField] private Button creditsBackButton;

	[Header("Intro / Iris transition")]
	[SerializeField] private RectTransform irisMask;   // circle Image + Mask component
	[SerializeField] private float irisSize = 2400f;
	[SerializeField] private float irisOpenTime = 1.2f;
	[SerializeField] private float irisCloseTime = 0.8f;
	[SerializeField] private TMP_Text titleText;
	[SerializeField] private float buttonStagger = 0.1f;

	private readonly List<Resolution> options = new List<Resolution>();
	private Tween flickerTween;
	private bool busy;

	private void Awake()
	{
		if (playButton != null) playButton.onClick.AddListener(Play);
		if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
		if (creditsButton != null) creditsButton.onClick.AddListener(OpenCredits);
		if (quitButton != null) quitButton.onClick.AddListener(Quit);
		if (backButton != null) backButton.onClick.AddListener(CloseSettings);
		if (creditsBackButton != null) creditsBackButton.onClick.AddListener(CloseCredits);
	}

	private void Start()
	{
		Time.timeScale = 1f;
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;

		BuildResolutionDropdown();

		if (settingsPanel != null) settingsPanel.SetActive(false);
		if (creditsPanel != null) creditsPanel.SetActive(false);
		if (mainPanel != null) mainPanel.SetActive(true);

		PlayIntro();
	}

	// ---------- Intro ----------

	private void PlayIntro()
	{
		busy = true;
		Sequence seq = DOTween.Sequence().SetLink(gameObject);

		// 1. Iris opens (masked transition)
		if (irisMask != null)
		{
			irisMask.sizeDelta = Vector2.zero;
			seq.Append(irisMask.DOSizeDelta(Vector2.one * irisSize, irisOpenTime).SetEase(Ease.OutCubic));
		}

		// 2. Title fades in
		if (titleText != null)
		{
			titleText.alpha = 0f;
			seq.Insert(irisOpenTime * 0.3f, titleText.DOFade(1f, 0.8f));
		}

		// 3. Buttons fade + pop in one after another
		float t = irisOpenTime * 0.5f;
		foreach (Button b in new[] { playButton, settingsButton, creditsButton, quitButton })
		{
			if (b == null) continue;
			CanvasGroup g = b.GetComponent<CanvasGroup>();
			if (g == null) g = b.gameObject.AddComponent<CanvasGroup>();

			g.alpha = 0f;
			b.transform.localScale = Vector3.one * 0.85f;
			seq.Insert(t, g.DOFade(1f, 0.35f));
			seq.Insert(t, b.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
			t += buttonStagger;
		}

		seq.OnComplete(() =>
		{
			busy = false;
			StartTitleFlicker();
		});
	}

	// Occasional horror-style flicker on the title
	private void StartTitleFlicker()
	{
		if (titleText == null) return;

		flickerTween = DOVirtual.DelayedCall(Random.Range(2.5f, 6f), () =>
		{
			flickerTween = titleText.DOFade(0.2f, 0.05f)
				.SetLoops(Random.Range(2, 4) * 2, LoopType.Yoyo)   // even count ends back at full alpha
				.SetLink(gameObject)
				.OnComplete(StartTitleFlicker);
		}).SetLink(gameObject);
	}

	// ---------- Buttons ----------

	public void Play()
	{
		if (busy) return;
		busy = true;
		flickerTween?.Kill();

		if (irisMask == null)
		{
			SceneManager.LoadScene(gameSceneName);
			return;
		}

		// Iris closes, then the game loads
		irisMask.DOSizeDelta(Vector2.zero, irisCloseTime)
			.SetEase(Ease.InCubic)
			.SetLink(gameObject)
			.OnComplete(() => SceneManager.LoadScene(gameSceneName));
	}

	public void OpenSettings() => SwitchPanel(mainPanel, settingsPanel);

	public void CloseSettings() => SwitchPanel(settingsPanel, mainPanel);

	public void OpenCredits() => SwitchPanel(mainPanel, creditsPanel);

	public void CloseCredits() => SwitchPanel(creditsPanel, mainPanel);

	public void Quit()
	{
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
		Application.Quit();
#endif
	}

	private void SwitchPanel(GameObject from, GameObject to)
	{
		if (busy || from == null || to == null) return;
		busy = true;
		GetPanel(from).Hide(() => GetPanel(to).Show(() => busy = false));
	}

	private static PanelAnimator GetPanel(GameObject go)
	{
		if (!go.TryGetComponent(out PanelAnimator p)) p = go.AddComponent<PanelAnimator>();
		return p;
	}

	// ---------- Resolution (unchanged) ----------

	private void BuildResolutionDropdown()
	{
		if (resolutionDropdown == null) return;

		options.Clear();
		foreach (Resolution r in Screen.resolutions)
		{
			int existing = options.FindIndex(o => o.width == r.width && o.height == r.height);
			if (existing >= 0) options[existing] = r;
			else options.Add(r);
		}

		List<string> labels = new List<string>();
		int current = options.Count - 1;
		for (int i = 0; i < options.Count; i++)
		{
			labels.Add($"{options[i].width} x {options[i].height}");
			if (options[i].width == Screen.width && options[i].height == Screen.height)
				current = i;
		}

		resolutionDropdown.onValueChanged.RemoveAllListeners();
		resolutionDropdown.ClearOptions();
		resolutionDropdown.AddOptions(labels);
		resolutionDropdown.SetValueWithoutNotify(current);
		resolutionDropdown.RefreshShownValue();
		resolutionDropdown.onValueChanged.AddListener(SetResolution);
	}

	private void SetResolution(int index)
	{
		if (index < 0 || index >= options.Count) return;
		Resolution r = options[index];
		Screen.SetResolution(r.width, r.height, Screen.fullScreenMode);
	}
}
