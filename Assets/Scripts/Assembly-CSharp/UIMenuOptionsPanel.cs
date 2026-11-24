using System;
using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;
using System.Runtime.CompilerServices;using Rewired;using TMPro;using UnityEngine.EventSystems;using UnityEngine.SceneManagement;using UnityEngine.SocialPlatforms;
public class UIMenuOptionsPanel : AUIPanel
{
	public readonly AEvent OnClearSaveRequested;

	[SerializeField]
	private Transform m_ButtonDir;

	[SerializeField]
	private UIOptionButton m_OptionButtonTemplate;

	[SerializeField]
	private UIMainMenuButton m_ButtonTemplate;

	[SerializeField]
	private UIOptionShuffle m_ShuffleButtonTemplate;

	[SerializeField]
	private LocalizedTMP_Text m_MessageTemplate;

	[SerializeField]
	private LocalizedTMP_Text m_CategoryTemplate;

	private UIOptionShuffle m_LanguageShuffle;

	private LocalizedTMP_Text m_LanguageMessage;

	private LocalizedTMP_Text m_CategoryDisplay;

	private UIOptionShuffle m_ResolutionShuffle;

	private UIOptionShuffle m_WindowModeShuffle;

	private UIMainMenuButton m_ApplyChangesButton;

	private UIOptionButton m_VSyncButton;

	private LocalizedTMP_Text m_CategoryAudio;

	private UIOptionShuffle m_MusicShuffle;

	private UIOptionShuffle m_SFXShuffle;

	private UIOptionButton m_MuteButton;

	private LocalizedTMP_Text m_CategoryAccessibility;

	private UIOptionButton m_VibrationButton;

	private UIOptionButton m_PullControlsButton;

	private UIOptionButton m_UnlockLevelsButton;

	private UIOptionButton m_ReduceMotionButton;

	private LocalizedTMP_Text m_CategoryOther;

	private UIMainMenuButton m_LoginButton;

	private UIMainMenuButton m_AchievementButton;

	private UIOptionButton m_BatteryButton;

	private UIMainMenuButton m_ClearButton;

	private UIMainMenuButton m_LVLTestButton;

	private UIOptionButton m_ExpoModeButton;

	private UIMainMenuButton m_ExpoClearAndPlayButton;

	private Selectable m_PrevCreatedSelectable;

	private const string ENABLED_BUTTON = "menu_options_enabled";

	private const string DISABLED_BUTTON = "menu_options_disabled";

	private const string LANGUAGE_LABEL = "menu_options_language";

	private const string LANGUAGE_BUTTON = "language_name";

	private const string LANGUAGE_MESSAGE = "menu_options_languagemessage";

	private const string CATEGORY_DISPLAY = "menu_options_category_display";

	private const string RESOLUTION_LABEL = "menu_options_resolution";

	private const string WINDOWMODE_LABEL = "menu_options_windowmode";

	private const string APPLY_SETTINGS = "menu_options_applysettings";

	private const string VSYNC_LABEL = "menu_options_vsync";

	private const string CATEGORY_AUDIO = "menu_options_category_sounds";

	private const string MUSIC_LABEL = "menu_options_musicvolume";

	private const string SOUND_LABEL = "menu_options_soundvolume";

	private const string MUTE_LABEL = "menu_options_mute";

	private const string CATEGORY_ACCESSIBILITY = "menu_options_category_accessibility";

	private const string PULL_CONTROLS_LABEL = "menu_options_pullcontrols";

	private const string PULL_CONTROLS_REGULAR_LABEL = "menu_options_pullcontrols_regular";

	private const string PULL_CONTROLS_INVERTED_LABEL = "menu_options_pullcontrols_inverted";

	private const string UNLOCK_LEVELS_LABEL = "menu_options_unlocklevels";

	private const string REDUCED_MOTION_ACCESSIBILITY = "menu_options_reducedmotion";

	private const string CATEGORY_OTHER = "menu_options_category_other";

	private const string ACHIEVEMENTS_LABEL = "menu_achievements";

	private const string LOGIN_LABEL = "menu_options_login";

	private const string VIBRATION_LABEL = "menu_options_vibration";

	private const string BATTERY_LABEL = "menu_options_battery";

	private const string CLEAR_LABEL = "menu_options_clear";

	private const string LVL_TEST_LABEL = "menu_options_lvltest";

	private const string DEBUG_EXPO_MODE_LABEL = "EXPO MODE";

	private const string DEBUG_EXPO_MODE_ON = "ON";

	private const string DEBUG_EXPO_MODE_OFF = "OFF";

	private const string DEBUG_EXPO_CLEAR_AND_PLAY = "Clear And Play";

	private OptionsManager m_Options;

	private List<EQuality> m_QualityList;

	private List<FullScreenMode> m_WindowModesList;

	[SerializeField]
	[Space]
	private RectTransform m_ScrollRect;

	[SerializeField]
	private RectTransform m_Contents;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public RectTransform Contents 	{
		get
		{
			return m_Contents;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		GameObject gameObject = m_OptionButtonTemplate.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = m_ButtonTemplate.gameObject;
		gameObject2.SetActive(value: false);
		GameObject gameObject3 = m_ShuffleButtonTemplate.gameObject;
		gameObject3.SetActive(value: false);
		GameObject gameObject4 = m_MessageTemplate.gameObject;
		gameObject4.SetActive(value: false);
		GameObject gameObject5 = m_CategoryTemplate.gameObject;
		gameObject5.SetActive(value: false);
	}

	public override void Initialize()
	{
		base.Initialize();
		InitializeOptions();
	}

	protected override void HandleShow()
	{
		base.HandleShow();
		ResetSelection();
	}

	public void ResetSelection()
	{
		if (EventSystem.current != null && m_LanguageShuffle != null)
		{
			EventSystem.current.SetSelectedGameObject(m_LanguageShuffle.gameObject);
		}
	}

	public void ResetSelectionToClearSave()
	{
		if (m_ClearButton != null)
		{
			EventSystem current = EventSystem.current;
			if (current != null)
			{
				EventSystem current2 = EventSystem.current;
				GameObject selectedGameObject = m_ClearButton.gameObject;
				current2.SetSelectedGameObject(selectedGameObject);
				return;
			}
		}
		ResetSelection();
	}

	protected void InitializeOptions()
	{
		m_Options = GolfManager.Instance.Options;
		m_LanguageShuffle = InstantiateShuffleButton(LANGUAGE_LABEL, LANGUAGE_BUTTON, HandleLanguageChanged, isKey: true);
		m_LanguageMessage = InstantiateMessage(LANGUAGE_MESSAGE);
		int num = LocalizationCodes.LANGUAGE_ORDER.IndexOf(m_Options.Language);
		SetShuffleState(m_LanguageShuffle, num, LocalizationCodes.LANGUAGE_ORDER.Count - 1);
		m_CategoryAudio = InstantiateCategory(CATEGORY_AUDIO);
		string audioButtonLabel = GetAudioButtonLabel(m_Options.MusicVolume, out var isKey);
		m_MusicShuffle = InstantiateShuffleButton(MUSIC_LABEL, audioButtonLabel, HandleMusicValueChanged, isKey);
		SetShuffleState(m_MusicShuffle, m_Options.MusicVolume, 100);
		string audioButtonLabel2 = GetAudioButtonLabel(m_Options.SFXVolume, out isKey);
		m_SFXShuffle = InstantiateShuffleButton(SOUND_LABEL, audioButtonLabel2, HandleSFXValueChanged, isKey);
		SetShuffleState(m_SFXShuffle, m_Options.SFXVolume, 100);
		m_MuteButton = InstantiateOptionButton(MUTE_LABEL, GetToggleButtonLabel(m_Options.IsMute()), HandleMuteSound);
		m_CategoryAccessibility = InstantiateCategory(CATEGORY_ACCESSIBILITY);
		m_PullControlsButton = InstantiateOptionButton(PULL_CONTROLS_LABEL, m_Options.PullControls ? PULL_CONTROLS_INVERTED_LABEL : PULL_CONTROLS_REGULAR_LABEL, HandlePullControlsChanged);
		m_UnlockLevelsButton = InstantiateOptionButton(UNLOCK_LEVELS_LABEL, GetToggleButtonLabel(m_Options.DEBUG_UnlockAll), HandleLevelUnlockRequested);
		m_ReduceMotionButton = InstantiateOptionButton(REDUCED_MOTION_ACCESSIBILITY, GetToggleButtonLabel(m_Options.IsReduceMotionOn), HandleReduceMotionAccessibility);
		m_CategoryOther = InstantiateCategory(CATEGORY_OTHER);
		if (!PlatformManager.IsTablet)
		{
			bool authenticated = Social.localUser.authenticated;
			m_AchievementButton = InstantiateButton(ACHIEVEMENTS_LABEL, HandleAchievementsUIRequested);
			m_AchievementButton.SetInteractable(authenticated);
		}
		m_VibrationButton = InstantiateOptionButton(VIBRATION_LABEL, GetToggleButtonLabel(m_Options.Vibration), HandleVibrationChanged);
		m_BatteryButton = InstantiateOptionButton(BATTERY_LABEL, GetToggleButtonLabel(m_Options.BatterySaver), HandleBatteryChanged);
		m_ClearButton = InstantiateButton(CLEAR_LABEL, HandleClearDataRequested);
		if (GolfManager.Instance.IsDebugActive)
		{
			m_LVLTestButton = InstantiateButton(LVL_TEST_LABEL, HandleLVLTestRequested);
		}
	}

	protected LocalizedTMP_Text InstantiateMessage(string key)
	{
		LocalizedTMP_Text localizedTMP_Text = UnityEngine.Object.Instantiate(m_MessageTemplate, m_ButtonDir);
		localizedTMP_Text.SetKey(key);
		localizedTMP_Text.gameObject.SetActive(value: true);
		return localizedTMP_Text;
	}

	protected LocalizedTMP_Text InstantiateCategory(string key)
	{
		LocalizedTMP_Text localizedTMP_Text = UnityEngine.Object.Instantiate(m_CategoryTemplate, m_ButtonDir);
		localizedTMP_Text.SetKey(key);
		localizedTMP_Text.gameObject.SetActive(value: true);
		return localizedTMP_Text;
	}

	protected UIOptionButton InstantiateOptionButton(string labelKey, string buttonKey, Action callback, bool localizeButtonKey = true)
	{
		UIOptionButton uIOptionButton = UnityEngine.Object.Instantiate(m_OptionButtonTemplate, m_ButtonDir);
		uIOptionButton.SetOptionLabelKey(labelKey);
		uIOptionButton.SetLabelText(buttonKey, localizeButtonKey);
		m_Binder.Bind(uIOptionButton.OnEnter, HandleButtonSelected);
		m_Binder.Bind(uIOptionButton.OnSelected, HandleButtonSelected);
		m_Binder.Bind(uIOptionButton.OnClicked, HandleButtonClicked);
		m_Binder.Bind(uIOptionButton.OnClicked, callback);
		uIOptionButton.gameObject.SetActive(value: true);
		return uIOptionButton;
	}

	protected UIMainMenuButton InstantiateButton(string key, Action callback)
	{
		UIMainMenuButton uIMainMenuButton = UnityEngine.Object.Instantiate(m_ButtonTemplate, m_ButtonDir);
		uIMainMenuButton.SetLabelText(key, isKey: true);
		m_Binder.Bind(uIMainMenuButton.OnEnter, HandleButtonSelected);
		m_Binder.Bind(uIMainMenuButton.OnSelected, HandleButtonSelected);
		m_Binder.Bind(uIMainMenuButton.OnClicked, HandleButtonClicked);
		m_Binder.Bind(uIMainMenuButton.OnClicked, callback);
		m_PrevCreatedSelectable = uIMainMenuButton.Button;
		uIMainMenuButton.gameObject.SetActive(value: true);
		return uIMainMenuButton;
	}

	protected UIOptionShuffle InstantiateShuffleButton(string labelKey, string value, Action<int> callback, bool isKey)
	{
		UIOptionShuffle uIOptionShuffle = UnityEngine.Object.Instantiate(m_ShuffleButtonTemplate, m_ButtonDir);
		uIOptionShuffle.Initialize(value, labelKey, isKey);
		m_Binder.Bind(uIOptionShuffle.OnEnter, HandleShuffleSelected);
		m_Binder.Bind(uIOptionShuffle.OnSelected, HandleShuffleSelected);
		m_Binder.Bind(uIOptionShuffle.OnShuffleButtonClicked, HandleButtonClicked);
		m_Binder.Bind(uIOptionShuffle.OnShuffleButtonClicked, callback);
		m_PrevCreatedSelectable = uIOptionShuffle;
		uIOptionShuffle.gameObject.SetActive(value: true);
		return uIOptionShuffle;
	}

	private string GetToggleButtonLabel(bool isEnabled)
	{
		return isEnabled ? ENABLED_BUTTON : DISABLED_BUTTON;
	}

	private void AdjustScrollRectPosition(RectTransform target)
	{
		ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
		if ((lastActiveControllerType | ControllerType.Joystick) != ControllerType.Joystick)
		{
			return;
		}
		float y = target.localPosition.y;
		float num = target.sizeDelta.y * 0.5f;
		float height = m_ScrollRect.rect.height;
		if (Mathf.Abs(y) + num > height + m_Contents.anchoredPosition.y)
		{
			m_Contents.anchoredPosition += Vector2.up * (Mathf.Abs(y) + num - (height + m_Contents.anchoredPosition.y) + 10f);
		}
		else if (Mathf.Abs(y) - num < m_Contents.anchoredPosition.y)
		{
			m_Contents.anchoredPosition += Vector2.down * (m_Contents.anchoredPosition.y - (Mathf.Abs(y) - num) + 10f);
		}
	}

	private void HandleButtonSelected(UIButton button)
	{
		RectTransform rectTransform = button.RectTransform;
		AdjustScrollRectPosition(rectTransform);
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleShuffleSelected(UIOptionShuffle shuffle)
	{
		AdjustScrollRectPosition(shuffle.transform as RectTransform);
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleButtonClicked()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
	}

	private void HandleLanguageChanged(int value)
	{
		int num = LocalizationCodes.LANGUAGE_ORDER.IndexOf(m_Options.Language);
		int num2 = Mathf.Clamp(num + value, 0, LocalizationCodes.LANGUAGE_ORDER.Count - 1);
		m_Options.Language = LocalizationCodes.LANGUAGE_ORDER[num2];
		SetShuffleState(m_LanguageShuffle, num2, LocalizationCodes.LANGUAGE_ORDER.Count - 1);
		m_LanguageShuffle.SetValueKey(LANGUAGE_BUTTON);
	}

	private void HandleResolutionChanged(int value)
	{
		int num = m_Options.AvailableResolutions.IndexOf(m_Options.Str2Res(m_Options.Resolution));
		int num2 = Mathf.Clamp(num + value, 0, m_Options.AvailableResolutions.Count - 1);
		m_Options.Resolution = m_Options.Res2Str(m_Options.AvailableResolutions[num2]);
		SetShuffleState(m_ResolutionShuffle, num2, m_Options.AvailableResolutions.Count - 1);
		m_ResolutionShuffle.SetValueText(m_Options.Resolution);
		m_ApplyChangesButton.ActivateButton();
	}

	private void HandleWindowModeChanged(int offset)
	{
		if (GolfManager.Instance.Platform.IsSteamDeck)
		{
			return;
		}
		int num = m_Options.WindowMode + offset;
		if (num == 2)
		{
			num += offset;
		}
		num = Mathf.Clamp(num, 0, m_WindowModesList.Count - 1);
		m_Options.WindowMode = num;
		SetShuffleState(m_WindowModeShuffle, num, m_WindowModesList.Count - 1);
		m_WindowModeShuffle.SetValueKey(m_Options.GetWindowModeKey());
		m_ApplyChangesButton.ActivateButton();
	}

	private void HandleMusicValueChanged(int value)
	{
		int num = m_Options.MusicVolume + value * 10;
		SetShuffleState(m_MusicShuffle, num, 100);
		if (num < 0 || num > 100)
		{
			return;
		}
		if (num != 0 && m_Options.IsMute())
		{
			m_MuteButton.SetLabelText(GetToggleButtonLabel(isEnabled: false), isKey: true);
			m_Options.MuteSound(mute: false, loadValues: false);
		}
		m_Options.MusicVolume = num;
		m_MusicShuffle.SetValueText(m_Options.MusicVolumeText);
		CheckForMute();
	}

	private void HandleSFXValueChanged(int value)
	{
		int num = m_Options.SFXVolume + value * 10;
		SetShuffleState(m_SFXShuffle, num, 100);
		if (num < 0 || num > 100)
		{
			return;
		}
		if (num != 0 && m_Options.IsMute())
		{
			m_MuteButton.SetLabelText(GetToggleButtonLabel(isEnabled: false), isKey: true);
			m_Options.MuteSound(mute: false, loadValues: false);
		}
		m_Options.SFXVolume = num;
		m_SFXShuffle.SetValueText(m_Options.SFXVolumeText);
		CheckForMute();
	}

	private void HandleMuteSound()
	{
		m_Options.MuteSound(!m_Options.IsMute(), loadValues: true);
		SetShuffleState(m_MusicShuffle, m_Options.MusicVolume, 100);
		SetShuffleState(m_SFXShuffle, m_Options.SFXVolume, 100);
		m_MusicShuffle.SetValueText(m_Options.MusicVolumeText);
		m_SFXShuffle.SetValueText(m_Options.SFXVolumeText);
		m_MuteButton.SetLabelText(GetToggleButtonLabel(m_Options.IsMute()), isKey: true);
	}

	private void CheckForMute()
	{
		if (m_Options.MusicVolume != 0 || m_Options.SFXVolume != 0)
		{
			return;
		}
		m_MuteButton.SetLabelText(GetToggleButtonLabel(isEnabled: true), isKey: true);
		m_Options.ForceMute(mute: true);
	}

	private string GetAudioButtonLabel(int value, out bool isKey)
	{
		isKey = false;
		return value.ToString() + "%";
	}

	private void HandleVibrationChanged()
	{
		OptionsManager options = GolfManager.Instance.Options;
		options.Vibration = !options.Vibration;
		m_VibrationButton.SetLabelText(GetToggleButtonLabel(options.Vibration), isKey: true);
	}

	private void HandleBatteryChanged()
	{
		OptionsManager options = GolfManager.Instance.Options;
		options.BatterySaver = !options.BatterySaver;
		m_BatteryButton.SetLabelText(GetToggleButtonLabel(options.BatterySaver), isKey: true);
	}

	private void HandleVSyncChanged()
	{
		OptionsManager options = GolfManager.Instance.Options;
		options.ToggleVSync();
		m_VSyncButton.SetLabelText(GetToggleButtonLabel(options.VSync), isKey: true);
	}

	private void HandlePullControlsChanged()
	{
		OptionsManager options = GolfManager.Instance.Options;
		options.PullControls = !options.PullControls;
		m_PullControlsButton.SetLabelText(options.PullControls ? PULL_CONTROLS_INVERTED_LABEL : PULL_CONTROLS_REGULAR_LABEL, isKey: true);
	}

	private void HandleExpoModeToggled()
	{
		OptionsManager options = GolfManager.Instance.Options;
		options.DEBUG_ExpoMode = !options.DEBUG_ExpoMode;
		m_ExpoModeButton.SetLabelText(options.DEBUG_ExpoMode ? DEBUG_EXPO_MODE_ON : DEBUG_EXPO_MODE_OFF, isKey: true);
	}

	private void HandleExpoClearAndPlay()
	{
		GolfManager.Instance.DEBUG_ExpoModeClearAndPlay();
	}

	private void HandleAchievementsUIRequested()
	{
		GolfManager.Instance.Achievements.ShowUI();
	}

	private void HandleClearDataRequested()
	{
		OnClearSaveRequested.Invoke();
	}

	private void HandleApplyChangesRequested()
	{
		m_Options.ApplyChanges();
		if (m_VSyncButton.gameObject != null)
		{
			EventSystem.current.SetSelectedGameObject(m_VSyncButton.gameObject);
		}
		else if (m_MusicShuffle.gameObject != null)
		{
			EventSystem.current.SetSelectedGameObject(m_MusicShuffle.gameObject);
		}
		m_ApplyChangesButton.DeactivateButton();
	}

	private void HandleLevelUnlockRequested()
	{
		m_Options.DEBUG_UnlockAll = !m_Options.DEBUG_UnlockAll;
		GolfManager.Instance.DEBUG_SetLevelUnlockActive();
		m_UnlockLevelsButton.SetLabelText(GetToggleButtonLabel(m_Options.DEBUG_UnlockAll), isKey: true);
	}

	private void HandleReduceMotionAccessibility()
	{
		m_Options.IsReduceMotionOn = !m_Options.IsReduceMotionOn;
		m_ReduceMotionButton.SetLabelText(GetToggleButtonLabel(m_Options.IsReduceMotionOn), isKey: true);
	}

	private void HandleLVLTestRequested()
	{
		SceneManager.LoadScene(4);
	}

	protected void SetShuffleState(UIOptionShuffle shuffle, int value, int upBorder, int downBorder = 0)
	{
		if (value <= downBorder)
		{
			shuffle.DeactivateLeftButton();
		}
		else if (!shuffle.IsLeftButtonActive)
		{
			shuffle.ActivateLeftButton();
		}
		if (value >= upBorder)
		{
			shuffle.DeactivateRightButton();
		}
		else if (!shuffle.IsRightButtonActive)
		{
			shuffle.ActivateRightButton();
		}
	}

	public UIMenuOptionsPanel()
	{
		OnClearSaveRequested = new AEvent();
		m_QualityList = new List<EQuality>
		{
			EQuality.Low,
			EQuality.Medium,
			EQuality.High
		};
		m_WindowModesList = new List<FullScreenMode>
		{
			FullScreenMode.ExclusiveFullScreen,
			FullScreenMode.FullScreenWindow,
			FullScreenMode.MaximizedWindow,
			FullScreenMode.Windowed
		};
	}
}
