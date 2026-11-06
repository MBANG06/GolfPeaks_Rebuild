using System;
using LSTools;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
	public readonly AEvent<float> OnMusicVolumeChanged;

	public readonly AEvent<float> OnSFXVolumeChanged;

	[SerializeField]
	private AudioMixer m_Mixer;

	[SerializeField]
	private MusicPlayer m_MusicPlayer;

	[Header("Sources")]
	[SerializeField]
	private AudioSource m_ButtonSelectSFX;

	[SerializeField]
	private AudioSource m_ButtonClickSFX;

	[SerializeField]
	private AudioSource m_ButtonInvalidSFX;

	[SerializeField]
	private AudioSource m_LevelButtonSelectSFX;

	[SerializeField]
	private AudioSource m_LevelButtonClickSFX;

	[NonSerialized]
	private OptionsManager m_Options;

	private const string MUSIC_VOLUME = "mus_volume";

	private const string SFX_VOLUME = "sfx_volume";

	public const int VOLUME_START = 70;

	private const int VOLUME_MAX = 100;

	private const int VOLUME_STEP = 10;

	public static readonly Vector2 VOLUME_RANGE;

	public MusicPlayer MusicPlayer => null;

	public void Initialize()
	{
	}

	public void Uninitialize()
	{
	}

	private void Start()
	{
	}

	public void PlaySFX(ESFXType type)
	{
	}

	public void StopSFX(ESFXType type)
	{
	}

	protected virtual AudioSource GetSourceSFX(ESFXType type)
	{
		return null;
	}

	public void PlaySource(AudioSource source)
	{
	}

	public void StopSource(AudioSource source)
	{
	}

	public void FadeOutMusic()
	{
	}

	public bool IsMusicActive()
	{
		return false;
	}

	public int GetMusicVolume()
	{
		return 0;
	}

	public void UpdateMusicVolume()
	{
	}

	public void ToggleMusicVolume()
	{
	}

	public bool IsSFXActive()
	{
		return false;
	}

	public int GetSFXVolume()
	{
		return 0;
	}

	public void UpdateSFXVolume()
	{
	}

	public void ToggleSFXVolume()
	{
	}

	private float GetMixerValue(string name)
	{
		return 0f;
	}

	private int ToggleIntVolume(int value)
	{
		return 0;
	}

	private float CalculateFloatVolume(int value)
	{
		return 0f;
	}
}
