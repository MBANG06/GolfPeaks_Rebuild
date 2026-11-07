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

	public MusicPlayer MusicPlayer 	{
		get
		{
			return m_MusicPlayer;
		}
	}

	public void Initialize()
	{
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
		AudioManager sourceSFX = (AudioManager)(object)GetSourceSFX(type);
		sourceSFX.PlaySource((AudioSource)(object)sourceSFX);
	}

	public void StopSFX(ESFXType type)
	{
		AudioManager sourceSFX = (AudioManager)(object)GetSourceSFX(type);
		sourceSFX.StopSource((AudioSource)(object)sourceSFX);
	}

	protected virtual AudioSource GetSourceSFX(ESFXType type)
	{
		return null;
	}

	public void PlaySource(AudioSource source)
	{
		//IL_00be: Expected Obj, but got I4
		if (!(source != null))
		{
			return;
		}
		AudioClip clip = source.clip;
		if (!(clip != null))
		{
			return;
		}
		if (source.isPlaying)
		{
			bool loop = source.loop;
			bool flag = !loop;
			object obj = !flag;
			if (obj == null)
			{
				source.Stop();
			}
		}
		if (!source.isPlaying)
		{
			source.Play();
		}
	}

	public void StopSource(AudioSource source)
	{
		if (source != null)
		{
			AudioClip clip = source.clip;
			if (clip != null && source.isPlaying)
			{
				source.Stop();
			}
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
		if (m_Mixer != null && m_Options != null)
		{
			int musicVolume = m_Options.MusicVolume;
			int num = musicVolume - 10;
			int musicVolume2 = ((num < 0) ? 100 : num);
			m_Options.MusicVolume = musicVolume2;
			UpdateMusicVolume();
		}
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
		if (m_Mixer != null && m_Options != null)
		{
			int sFXVolume = m_Options.SFXVolume;
			int num = sFXVolume - 10;
			int sFXVolume2 = ((num < 0) ? 100 : num);
			m_Options.SFXVolume = sFXVolume2;
			UpdateSFXVolume();
		}
	}

	private float GetMixerValue(string name)
	{
		//IL_002d: Expected F4, but got I4
		bool flag = m_Mixer != null;
		bool flag2 = !flag;
		float result = 0f;
		if (!flag2)
		{
			bool flag3 = m_Mixer.GetFloat(name, out var value);
			result = value;
		}
		return result;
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
		return 0f;
	}
}
