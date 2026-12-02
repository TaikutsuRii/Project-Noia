using UnityEngine;
using UnityEngine.UI;

// Put this on a UI Slider. It saves the value and applies it to the music in the current scene.
[RequireComponent(typeof(Slider))]
public class MusicVolumeSlider : MonoBehaviour
{
	private Slider slider;

	private void Awake()
	{
		slider = GetComponent<Slider>();
		slider.minValue = 0f;
		slider.maxValue = 1f;
		slider.onValueChanged.AddListener(OnValueChanged);
	}

	private void OnEnable()
	{
		// Show the saved value without triggering a change
		slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(MusicPlayer.VolumeKey, MusicPlayer.DefaultVolume));
	}

	private void OnValueChanged(float value)
	{
		PlayerPrefs.SetFloat(MusicPlayer.VolumeKey, value);

		if (MusicPlayer.Instance != null)
			MusicPlayer.Instance.SetVolume(value);
	}

	private void OnDisable()
	{
		PlayerPrefs.Save();
	}
}
