using System;
using System.Collections.Generic;
using LSTools;
using UnityEngine;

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
			string defaultValue = LocalizationCodes.GetCodeForLanguage(Application.systemLanguage);
			if (string.IsNullOrEmpty(defaultValue))
			{
				defaultValue = LocalizationCodes.DEFAULT;
			}
			string text = m_Save.LoadSetting<string>(LANGUAGE, defaultValue);
			return string.IsNullOrEmpty(text) ? defaultValue : text;
		}
		set
		{
			string target = string.IsNullOrEmpty(value) ? LocalizationCodes.DEFAULT : value;
			m_Save.SaveSetting<object>(LANGUAGE, target);
			UpdateLanguage();
		}
	}

	public int MusicVolume
	{
		get
		{
			return m_Save.LoadSetting<int>(MUSIC_VOLUME, 70);
		}
		set
		{
			m_Save.SaveSetting<int>(MUSIC_VOLUME, value);
			UpdateMusicVolume();
		}
	}

	public string MusicVolumeText => MusicVolume + "%";

	public string SFXVolumeText => SFXVolume + "%";

	public int SFXVolume
	{
		get
		{
			return m_Save.LoadSetting<int>(SFX_VOLUME, 70);
		}
		set
		{
			m_Save.SaveSetting<int>(SFX_VOLUME, value);
			UpdateSFXVolume();
		}
	}

	public bool Vibration
	{
		get
		{
			return m_Save.LoadSetting<bool>(VIBRATION, false);
		}
		set
		{
			m_Save.SaveSetting<bool>(VIBRATION, value);
			UpdateVibrations();
		}
	}

	public bool PullControls
	{
		get
		{
			return m_Save.LoadSetting<bool>(PULL_CONTROLS, false);
		}
		set
		{
			m_Save.SaveSetting<bool>(PULL_CONTROLS, value);
		}
	}

	public bool BatterySaver
	{
		get
		{
			return m_Save.LoadSetting<bool>(BATTERY_SAVER, false);
		}
		set
		{
			m_Save.SaveSetting<bool>(BATTERY_SAVER, value);
			UpdateBatterySaver();
		}
	}

	public bool VSync
	{
		get
		{
			return m_Save.LoadSetting<bool>(VSYNC, false);
		}
		private set
		{
			m_Save.SaveSetting<bool>(VSYNC, value);
			QualitySettings.vSyncCount = 0;
		}
	}

	public bool DEBUG_ExpoMode
	{
		get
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
			return m_Save.LoadSetting<bool>(DEBUG_UNLOCK_ALL, false);
		}
		set
		{
			m_Save.SaveSetting<bool>(DEBUG_UNLOCK_ALL, value);
		}
	}

	public bool DirtyVisuals => m_DirtyVisuals;

	public List<Resolution> AvailableResolutions
	{
		get
		{
			if (m_AvailableResolutions == null || m_AvailableResolutions.Count == 0)
			{
				m_AvailableResolutions = new List<Resolution>();
				RefreshRate currentRefreshRate = Screen.currentResolution.refreshRateRatio;
				for (int i = 0; i < Screen.resolutions.Length; i++)
				{
					Resolution resolution = Screen.resolutions[i];
					if (Math.Abs(resolution.refreshRateRatio.value - currentRefreshRate.value) < 0.0001)
					{
						m_AvailableResolutions.Add(resolution);
					}
				}
				if (m_AvailableResolutions.Count == 0)
				{
					for (int j = 0; j < Screen.resolutions.Length; j++)
					{
						Resolution resolution2 = Screen.resolutions[j];
						bool flag = false;
						for (int k = 0; k < m_AvailableResolutions.Count; k++)
						{
							if (m_AvailableResolutions[k].width == resolution2.width && m_AvailableResolutions[k].height == resolution2.height)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							m_AvailableResolutions.Add(resolution2);
						}
					}
					if (m_AvailableResolutions.Count == 0)
					{
						m_AvailableResolutions.Add(Screen.currentResolution);
					}
				}
			}
			return m_AvailableResolutions;
		}
	}

	private Resolution BiggestResolution
	{
		get
		{
			List<Resolution> availableResolutions = AvailableResolutions;
			if (availableResolutions == null || availableResolutions.Count == 0)
			{
				return Screen.currentResolution;
			}
			return availableResolutions[availableResolutions.Count - 1];
		}
	}

	public string Resolution
	{
		get
		{
			if (string.IsNullOrEmpty(m_DirtyResolution))
			{
				string defaultValue = Res2Str(BiggestResolution);
				m_DirtyResolution = m_Save.LoadSetting<string>(RESOLUTION, defaultValue);
			}
			return m_DirtyResolution;
		}
		set
		{
			m_DirtyResolution = value;
			m_DirtyVisuals = true;
		}
	}

	public int WindowMode
	{
		get
		{
			if (m_DirtyWindowMode == -1)
			{
				m_DirtyWindowMode = m_Save.LoadSetting<int>(WINDOW_MODE, 0);
			}
			return m_DirtyWindowMode;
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
			return m_Save.LoadSetting<bool>(MOTION_ACCESSIBILITY, false);
		}
		set
		{
			m_Save.SaveSetting<bool>(MOTION_ACCESSIBILITY, value);
		}
	}

	public OptionsManager(SaveManager save)
	{
		m_DirtyWindowMode = -1;
		m_WindowsModesDictionary = new Dictionary<FullScreenMode, string>
		{
			{
				FullScreenMode.ExclusiveFullScreen,
				"window_mode_exclusivefullscreen"
			},
			{
				FullScreenMode.FullScreenWindow,
				"window_mode_borderless"
			},
			{
				FullScreenMode.MaximizedWindow,
				"window_mode_maximized_window"
			},
			{
				FullScreenMode.Windowed,
				"window_mode_windowed"
			}
		};
		m_Save = save;
		UpdateLanguage();
		UpdateVibrations();
		QualitySettings.vSyncCount = 0;
		UpdateBatterySaver();
	}

	private void UpdateLanguage()
	{
		LocalizationManager.Language = Language;
	}

	private void UpdateMusicVolume()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Audio != null)
		{
			GolfManager.Instance.Audio.UpdateMusicVolume();
		}
	}

	private void UpdateSFXVolume()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Audio != null)
		{
			GolfManager.Instance.Audio.UpdateSFXVolume();
		}
	}

	public void UpdateVibrations()
	{
		if (GolfManager.Instance == null || GolfManager.Instance.Vibrations == null)
		{
			return;
		}
		if (Vibration)
		{
			GolfManager.Instance.Vibrations.TurnOnVibrations();
		}
		else
		{
			GolfManager.Instance.Vibrations.TurnOffVibrations();
		}
	}

	private void UpdateBatterySaver()
	{
		int targetFrameRate;
		if (BatterySaver)
		{
			targetFrameRate = 30;
		}
		else
		{
			int refreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
			if (refreshRate <= 0)
			{
				refreshRate = 60;
			}
			targetFrameRate = ((refreshRate > 120) ? 120 : refreshRate);
		}
		Application.targetFrameRate = targetFrameRate;
	}

	public void ToggleVSync()
	{
		VSync = !VSync;
	}

	private void UpdateVSync()
	{
		QualitySettings.vSyncCount = 0;
	}

	public string Res2Str(Resolution res)
	{
		return string.Format("{0}x{1}", res.width, res.height);
	}

	public Resolution Str2Res(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			string[] array = str.Split('x');
			int width;
			int height;
			if (array.Length >= 2 && int.TryParse(array[0], out width) && int.TryParse(array[1], out height) && width > 0 && height > 0)
			{
				Resolution result = default(Resolution);
				result.width = width;
				result.height = height;
				result.refreshRateRatio = Screen.currentResolution.refreshRateRatio;
				if (!AvailableResolutions.Contains(result))
				{
					List<Resolution> availableResolutions = AvailableResolutions;
					result.refreshRateRatio = availableResolutions[availableResolutions.Count - 1].refreshRateRatio;
				}
				return result;
			}
		}
		return BiggestResolution;
	}

	public void ApplyChanges()
	{
		m_Save.SaveSetting<object>(RESOLUTION, Resolution);
		m_Save.SaveSetting<int>(WINDOW_MODE, WindowMode);
		UpdateResolution();
		UpdateWindowMode();
		m_DirtyVisuals = false;
	}

	private void UpdateResolution()
	{
		Resolution resolution = Str2Res(Resolution);
		int windowMode = WindowMode;
		Screen.SetResolution(resolution.width, resolution.height, (FullScreenMode)windowMode);
	}

	private void UpdateWindowMode()
	{
		Screen.fullScreenMode = (FullScreenMode)WindowMode;
	}

	public string GetWindowModeKey()
	{
		string value;
		m_WindowsModesDictionary.TryGetValue((FullScreenMode)WindowMode, out value);
		return value;
	}

	public bool IsMute()
	{
		return m_Save.LoadSetting<bool>(SOUND_MUTE, false);
	}

	public void MuteSound(bool mute, bool loadValues = true)
	{
		bool wasMuted = IsMute();
		m_Save.SaveSetting<bool>(SOUND_MUTE, mute);
		if (mute)
		{
			if (!wasMuted)
			{
				List<int> value = new List<int> { MusicVolume, SFXVolume };
				m_Save.SaveSetting<List<int>>(MUTE, value);
			}
			MusicVolume = 0;
			SFXVolume = 0;
			return;
		}
		if (!loadValues)
		{
			return;
		}
		List<int> defaultValue = new List<int> { 50, 50 };
		List<int> obj = m_Save.LoadSetting<List<int>>(MUTE, defaultValue);
		if (obj == null || obj.Count < 2)
		{
			obj = defaultValue;
		}
		MusicVolume = obj[0];
		SFXVolume = obj[1];
	}

	public void ForceMute(bool mute)
	{
		m_Save.SaveSetting<bool>(SOUND_MUTE, mute);
	}
}
