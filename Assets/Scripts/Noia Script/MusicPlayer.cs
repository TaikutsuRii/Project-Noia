using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
	public const string VolumeKey = "MusicVolume";
	public const float DefaultVolume = 0.7f;

	public static MusicPlayer Instance { get; private set; }

	[SerializeField] private AudioClip music;
	[Tooltip("How loud this track is when the player's volume slider is at max")]
	[SerializeField, Range(0f, 1f)] private float trackVolume = 1f;
	[SerializeField] private float fadeInTime = 2f;
	[Tooltip("OFF: music pauses with the pause menu. ON: it keeps playing.")]
	[SerializeField] private bool playWhilePaused = false;

	private AudioSource source;
	private float userVolume;       // from the settings slider
	private float fadeFactor = 1f;  // 0 -> 1 during the fade-in
	private Tween fadeTween;

	private void Awake()
	{
		Instance = this;

		source = GetComponent<AudioSource>();
		source.clip = music;
		source.loop = true;
		source.playOnAwake = false;
		source.spatialBlend = 0f; // plain 2D music
		source.ignoreListenerPause = playWhilePaused;

		userVolume = PlayerPrefs.GetFloat(VolumeKey, DefaultVolume);
		fadeFactor = fadeInTime > 0f ? 0f : 1f;
		ApplyVolume();

		if (music != null) source.Play();
		else Debug.LogWarning("MusicPlayer: no music clip assigned.", this);

		if (fadeInTime > 0f)
		{
			fadeTween = DOTween.To(() => fadeFactor, x => { fadeFactor = x; ApplyVolume(); }, 1f, fadeInTime)
				.SetUpdate(true);
		}
	}

	// Called by the settings slider so the change is heard immediately
	public void SetVolume(float value)
	{
		userVolume = Mathf.Clamp01(value);
		ApplyVolume();
	}

	private void ApplyVolume()
	{
		source.volume = trackVolume * userVolume * fadeFactor;
	}

	private void OnDestroy()
	{
		fadeTween?.Kill();
		if (Instance == this) Instance = null;
	}
}
