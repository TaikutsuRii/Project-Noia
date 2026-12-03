using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	[Header("Scenes")]
	[Tooltip("Exact name of your game scene. Both scenes must be added to Build Settings.")]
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

	private readonly List<Resolution> options = new List<Resolution>();

	private void Awake()
	{
		if (playButton != null) playButton.onClick.AddListener(Play);
		if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
		if (quitButton != null) quitButton.onClick.AddListener(Quit);
		if (backButton != null) backButton.onClick.AddListener(CloseSettings);
		if (creditsButton != null) creditsButton.onClick.AddListener(OpenCredits);
		if (creditsBackButton != null) creditsBackButton.onClick.AddListener(CloseCredits);
	}

	private void Start()
	{
		Time.timeScale = 1f;
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;

		BuildResolutionDropdown();
		CloseSettings();
	}

	// ---------- Buttons ----------

	public void Play()
	{
		SceneManager.LoadScene(gameSceneName);
	}

	public void OpenSettings()
	{
		if (mainPanel != null) mainPanel.SetActive(false);
		if (creditsPanel != null) creditsPanel.SetActive(false);
		if (settingsPanel != null) settingsPanel.SetActive(true);
	}

	public void OpenCredits()
	{
		if (mainPanel != null) mainPanel.SetActive(false);
		if (settingsPanel != null) settingsPanel.SetActive(false);
		if (creditsPanel != null) creditsPanel.SetActive(true);
	}

	// Back to the main panel (hides settings and credits)
	public void CloseSettings()
	{
		if (settingsPanel != null) settingsPanel.SetActive(false);
		if (creditsPanel != null) creditsPanel.SetActive(false);
		if (mainPanel != null) mainPanel.SetActive(true);
	}

	public void CloseCredits() => CloseSettings();

	public void Quit()
	{
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
		Application.Quit();
#endif
	}

	// ---------- Resolution ----------

	private void BuildResolutionDropdown()
	{
		if (resolutionDropdown == null) return;

		// Screen.resolutions lists every refresh rate separately, so keep one entry per width x height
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
