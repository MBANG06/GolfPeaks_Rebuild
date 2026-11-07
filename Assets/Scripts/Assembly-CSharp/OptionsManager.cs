using System.Collections.Generic;
using UnityEngine;
using System;using LSTools;using Rewired;
public class OptionsManager
{
	private SaveManager m_Save;

	private const string LANGUAGE = "opt_language";

	private const string MUSIC_VOLUME = "opt_musicvolume";

	private const string SFX_VOLUME = "opt_sfxvolume";

	private const string VIBRATION = "opt_vibration";

	private const string PULL_CONTROLS = "opt_pull_controls";

	private const string BATTERY_SAVER = "opt_battery";

	private const string VSYNC = "opt_vsync";

	private const string DEBUG_EXPO_MODE = "opt_expo";

	private const string DEBUG_UNLOCK_ALL = "opt_unlock_all";

	private bool m_DirtyVisuals;

	private List<Resolution> m_AvailableResolutions;

	private const string RESOLUTION = "setting_resolution";

	private string m_DirtyResolution;

	private const string WINDOW_MODE = "setting_window_mode";

	private int m_DirtyWindowMode;

	private Dictionary<FullScreenMode, string> m_WindowsModesDictionary;

	private const string SOUND_MUTE = "setting_mute";

	private const string MUTE = "mute";

	private const string MOTION_ACCESSIBILITY = "reduce_motion_accessibility";

	public string Language
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int MusicVolume
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string MusicVolumeText => null;

	public string SFXVolumeText => null;

	public int SFXVolume
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool Vibration
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool PullControls
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool BatterySaver
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool VSync
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool DEBUG_ExpoMode
{		get
		{
			return false;
		}
		set
		{
		}
}
	public bool DEBUG_UnlockAll
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool DirtyVisuals 	{
		get
		{
			return m_DirtyVisuals;
		}
	}

	public List<Resolution> AvailableResolutions => null;

	private Resolution BiggestResolution => default;

	public string Resolution
{		get
		{
			return null;
		}
		set
		{
			m_DirtyResolution = value;
			m_DirtyVisuals = true;
		}
}
	public int WindowMode
{		get
		{
			return 0;
		}
		set
		{
			m_DirtyWindowMode = value;
			m_DirtyVisuals = true;
		}
}
	public bool IsReduceMotionOn
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public OptionsManager(SaveManager save)
	{
	}

	private void UpdateLanguage()
	{
		string language = Language;
		LocalizationManager.Language = language;
	}

	private void UpdateMusicVolume()
	{
	}

	private void UpdateSFXVolume()
	{
	}

	public void UpdateVibrations()
	{
	}

	private void UpdateBatterySaver()
	{
	}

	public void ToggleVSync()
	{
	}

	private void UpdateVSync()
	{
		QualitySettings.vSyncCount = 0;
	}

	public string Res2Str(Resolution res)
	{
		return null;
	}

	public Resolution Str2Res(string str)
	{
		return default;
	}

	public void ApplyChanges()
	{
	}

	private void UpdateResolution()
	{
		string resolution = Resolution;
		Resolution resolution2 = Str2Res(resolution);
		Resolution resolution3 = default;
		int width = resolution3.width;
		int height = resolution3.height;
		int windowMode = WindowMode;
		Screen.SetResolution(width, height, (FullScreenMode)windowMode);
	}

	private void UpdateWindowMode()
	{
	}

	public string GetWindowModeKey()
	{
		return null;
	}

	public bool IsMute()
	{
		return false;
	}

	public void MuteSound(bool mute, bool loadValues = true)
	{
	}

	public void ForceMute(bool mute)
	{
	}
}
