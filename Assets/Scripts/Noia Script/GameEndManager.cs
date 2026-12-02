using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameEndManager : MonoBehaviour
{
	public static GameEndManager Instance { get; private set; }

	[Header("References (auto-found if empty)")]
	[SerializeField] private PlayerSanity playerSanity;
	[SerializeField] private GameTimer gameTimer;
	[SerializeField] private EnemySpawner enemySpawner;

	[Header("Game Over (sanity hit zero)")]
	[SerializeField] private GameObject gameOverPanel;
	[SerializeField] private CanvasGroup gameOverContent;
	[SerializeField] private Button gameOverRetryButton;
	[SerializeField] private float gameOverFadeDelay = 0.5f;
	[SerializeField] private float gameOverFadeTime = 3f;

	[Header("Goodnight (objective done, reached the bed)")]
	[SerializeField] private CanvasGroup goodnightGroup;
	[SerializeField] private TMP_Text timeLeftText;
	[SerializeField] private string timeLeftFormat = "Time left: {0}";
	[FormerlySerializedAs("goodnightRetryButton")]
	[SerializeField] private Button goodnightMenuButton;
	[SerializeField] private string mainMenuSceneName = "MainMenu";
	[SerializeField] private float goodnightFadeTime = 3f;

	[Header("Polish")]
	[SerializeField] private RectTransform gameOverTitle;
	[SerializeField] private RectTransform gameOverRetryRect;
	[SerializeField] private CanvasGroup sceneFadeOverlay;   // full-screen black, alpha 0, inactive
	private bool loading;

	private bool ended;

	public bool HasEnded => ended;

	private static string FormatTime(int seconds) => $"{seconds / 60:00}:{seconds % 60:00}";

	private void Awake()
	{
		Instance = this;

		if (gameOverPanel != null) gameOverPanel.SetActive(false);
		if (goodnightGroup != null) goodnightGroup.gameObject.SetActive(false);

		if (gameOverRetryButton != null) gameOverRetryButton.onClick.AddListener(Retry);
		if (goodnightMenuButton != null) goodnightMenuButton.onClick.AddListener(GoToMainMenu);
	}

	private void Start()
	{
		if (playerSanity == null) playerSanity = FindAnyObjectByType<PlayerSanity>();
		if (gameTimer == null) gameTimer = FindAnyObjectByType<GameTimer>();
		if (enemySpawner == null) enemySpawner = FindAnyObjectByType<EnemySpawner>();

		if (playerSanity != null)
			playerSanity.OnSanityDepleted += GameOver;
	}

	private void OnDestroy()
	{
		if (playerSanity != null)
			playerSanity.OnSanityDepleted -= GameOver;
		if (Instance == this) Instance = null;
	}

	// ---------- Game over ----------

	public void GameOver()
	{
		if (ended) return;
		ended = true;

		FreezeWorld();
		if (gameTimer != null) gameTimer.PauseTimer();

		// Instant black screen
		if (gameOverPanel != null) gameOverPanel.SetActive(true);

		// GAME OVER text and retry button fade in slowly
		if (gameOverContent != null)
		{
			gameOverContent.alpha = 0f;
			gameOverContent.interactable = false;
			gameOverContent.blocksRaycasts = false;

			gameOverContent.DOFade(1f, gameOverFadeTime)
				.SetDelay(gameOverFadeDelay)
				.SetUpdate(true)
				.SetLink(gameOverContent.gameObject)
				.OnComplete(() =>
				{
					gameOverContent.interactable = true;
					gameOverContent.blocksRaycasts = true;
					if (gameOverRetryRect != null)
						gameOverRetryRect.DOPunchScale(Vector3.one * 0.12f, 0.4f, 6, 0.5f)
							.SetUpdate(true).SetLink(gameOverRetryRect.gameObject);
				});
		}

		// Title slowly creeps in from slightly too big
		if (gameOverTitle != null)
		{
			gameOverTitle.localScale = Vector3.one * 1.3f;
			gameOverTitle.DOScale(1f, gameOverFadeTime + gameOverFadeDelay)
				.SetEase(Ease.OutCubic).SetUpdate(true).SetLink(gameOverTitle.gameObject);
		}
	}

	// ---------- Goodnight ----------

	public void Win()
	{
		if (ended) return;
		ended = true;

		float timeLeft = gameTimer != null ? gameTimer.Remaining : 0f;

		FreezeWorld();
		if (gameTimer != null) gameTimer.StopTimer(); // also removes the timer's sanity drain

		int total = Mathf.CeilToInt(timeLeft);

		if (timeLeftText != null)
		{
			timeLeftText.text = string.Format(timeLeftFormat, FormatTime(0));
			DOVirtual.Float(0f, total, 1.5f, v =>
			{
				timeLeftText.text = string.Format(timeLeftFormat, FormatTime(Mathf.RoundToInt(v)));
			})
				.SetDelay(goodnightFadeTime * 0.6f)
				.SetEase(Ease.OutCubic)
				.SetLink(timeLeftText.gameObject);
		}


		// Slow fade into the goodnight screen
		if (goodnightGroup != null)
		{
			goodnightGroup.alpha = 0f;
			goodnightGroup.interactable = false;
			goodnightGroup.blocksRaycasts = true; // block clicks on anything underneath while fading
			goodnightGroup.gameObject.SetActive(true);

			goodnightGroup.DOFade(1f, goodnightFadeTime)
				.OnComplete(() => goodnightGroup.interactable = true);
		}

		ShowCursor();
	}

	// ---------- Shared ----------

	// Stops the player and every enemy so nothing keeps happening behind the end screen
	private void FreezeWorld()
	{
		if (enemySpawner != null) enemySpawner.StopSpawning();

		foreach (EnemyAI ai in FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
		{
			NavMeshAgent agent = ai.GetComponent<NavMeshAgent>();
			if (agent != null && agent.isOnNavMesh) agent.isStopped = true;

			EnemyTeleport teleport = ai.GetComponent<EnemyTeleport>();
			if (teleport != null) teleport.enabled = false;

			ai.enabled = false; // OnDisable also removes its sanity drain
		}

		if (playerSanity != null)
		{
			PlayerInteraction movement = playerSanity.GetComponent<PlayerInteraction>();
			if (movement != null) movement.enabled = false;

			// Stops the hiding script from re-enabling movement when E is pressed
			PlayerHiding hiding = playerSanity.GetComponent<PlayerHiding>();
			if (hiding != null) hiding.enabled = false;
		}
	}

	private void ShowCursor()
	{
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
	}

	public void Retry() =>
	FadeAndLoad(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));

	public void GoToMainMenu() =>
		FadeAndLoad(() => SceneManager.LoadScene(mainMenuSceneName));

	private void FadeAndLoad(System.Action load)
	{
		if (loading) return;
		loading = true;

		if (sceneFadeOverlay == null) { load(); return; }

		sceneFadeOverlay.gameObject.SetActive(true);
		sceneFadeOverlay.alpha = 0f;
		sceneFadeOverlay.blocksRaycasts = true;
		sceneFadeOverlay.DOFade(1f, 0.5f).SetUpdate(true).OnComplete(() => load());
	}
}
