using System;
using LSTools;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
	public readonly AEvent<float> OnMusicVolumeChanged = new AEvent<float>();

	public readonly AEvent<float> OnSFXVolumeChanged = new AEvent<float>();

	[SerializeField]
	private AudioMixer m_Mixer;

	[SerializeField]
	private MusicPlayer m_MusicPlayer;

	[Header("Sources")]
	[SerializeField]
	protected AudioSource m_ButtonSelectSFX;

	[SerializeField]
	protected AudioSource m_ButtonClickSFX;

	[SerializeField]
	protected AudioSource m_ButtonInvalidSFX;

	[SerializeField]
	protected AudioSource m_LevelButtonSelectSFX;

	[SerializeField]
	protected AudioSource m_LevelButtonClickSFX;

	[NonSerialized]
	private OptionsManager m_Options;

	private const string MUSIC_VOLUME = "mus_volume";

	private const string SFX_VOLUME = "sfx_volume";

	public const int VOLUME_START = 70;

	private const int VOLUME_MAX = 100;

	private const int VOLUME_STEP = 10;

	public static readonly Vector2 VOLUME_RANGE = new Vector2(-80f, 0f);

	public MusicPlayer MusicPlayer
	{
		get
		{
			return m_MusicPlayer;
		}
	}

	public void Initialize()
	{
		m_Options = (GolfManager.Instance != null) ? GolfManager.Instance.Options : null;
		UpdateMusicVolume();
		UpdateSFXVolume();
		if (m_MusicPlayer != null)
		{
			m_MusicPlayer.Initialize(this);
		}
	}

	public void Uninitialize()
	{
	}

	private void Start()
	{
		if (m_Options != null)
		{
			UpdateMusicVolume();
			UpdateSFXVolume();
		}
	}

	public void PlaySFX(ESFXType type)
	{
		PlaySource(GetSourceSFX(type));
	}

	public void StopSFX(ESFXType type)
	{
		StopSource(GetSourceSFX(type));
	}

	protected virtual AudioSource GetSourceSFX(ESFXType type)
	{
		switch (type)
		{
		case ESFXType.ButtonSelect:
			return m_ButtonSelectSFX;
		case ESFXType.ButtonClick:
			return m_ButtonClickSFX;
		case ESFXType.ButtonInvalid:
			return m_ButtonInvalidSFX;
		case ESFXType.LevelButtonSelect:
			return m_LevelButtonSelectSFX;
		case ESFXType.LevelButtonClick:
			return m_LevelButtonClickSFX;
		default:
			return null;
		}
	}

	public void PlaySource(AudioSource source)
	{
		if (source == null || source.clip == null)
		{
			return;
		}
		if (source.isPlaying && !source.loop)
		{
			source.Stop();
		}
		if (!source.isPlaying)
		{
			source.Play();
		}
	}

	public void StopSource(AudioSource source)
	{
		if (source != null && source.clip != null && source.isPlaying)
		{
			source.Stop();
		}
	}

	public void FadeOutMusic()
	{
		if (m_MusicPlayer != null)
		{
			m_MusicPlayer.FadeOut();
		}
	}

	public bool IsMusicActive()
	{
		return m_Options != null && m_Options.MusicVolume > 0;
	}

	public int GetMusicVolume()
	{
		return m_Options != null ? m_Options.MusicVolume : 0;
	}

	public void UpdateMusicVolume()
	{
		if (m_Mixer != null && m_Options != null)
		{
			float value = CalculateFloatVolume(m_Options.MusicVolume);
			m_Mixer.SetFloat(MUSIC_VOLUME, value);
			OnMusicVolumeChanged.Invoke(value);
		}
	}

	public void ToggleMusicVolume()
	{
		if (m_Mixer != null && m_Options != null)
		{
			m_Options.MusicVolume = ToggleIntVolume(m_Options.MusicVolume);
		}
	}

	public bool IsSFXActive()
	{
		return m_Options != null && m_Options.SFXVolume > 0;
	}

	public int GetSFXVolume()
	{
		return m_Options != null ? m_Options.SFXVolume : 0;
	}

	public void UpdateSFXVolume()
	{
		if (m_Mixer != null && m_Options != null)
		{
			float value = CalculateFloatVolume(m_Options.SFXVolume);
			m_Mixer.SetFloat(SFX_VOLUME, value);
			OnSFXVolumeChanged.Invoke(value);
		}
	}

	public void ToggleSFXVolume()
	{
		if (m_Mixer != null && m_Options != null)
		{
			m_Options.SFXVolume = ToggleIntVolume(m_Options.SFXVolume);
		}
	}

	private float GetMixerValue(string name)
	{
		if (m_Mixer == null)
		{
			return 0f;
		}
		m_Mixer.GetFloat(name, out var value);
		return value;
	}

	private int ToggleIntVolume(int value)
	{
		int num = value - 10;
		if (num >= 0)
		{
			return num;
		}
		return 100;
	}

	private float CalculateFloatVolume(int value)
	{
		int clamped = Mathf.Clamp(value, 0, VOLUME_MAX);
		return Mathf.Log10((float)clamped / 100f + 1E-05f) * 20f;
	}
}
