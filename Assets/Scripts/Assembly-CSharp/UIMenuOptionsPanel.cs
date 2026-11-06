using System;
using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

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

	protected override bool m_InitializeVisible => false;

	public RectTransform Contents => null;

	protected override void Awake()
	{
	}

	public override void Initialize()
	{
	}

	protected override void HandleShow()
	{
	}

	public void ResetSelection()
	{
	}

	public void ResetSelectionToClearSave()
	{
	}

	protected void InitializeOptions()
	{
	}

	protected LocalizedTMP_Text InstantiateMessage(string key)
	{
		return null;
	}

	protected LocalizedTMP_Text InstantiateCategory(string key)
	{
		return null;
	}

	protected UIOptionButton InstantiateOptionButton(string labelKey, string buttonKey, Action callback, bool localizeButtonKey = true)
	{
		return null;
	}

	protected UIMainMenuButton InstantiateButton(string key, Action callback)
	{
		return null;
	}

	protected UIOptionShuffle InstantiateShuffleButton(string labelKey, string value, Action<int> callback, bool isKey)
	{
		return null;
	}

	private string GetToggleButtonLabel(bool isEnabled)
	{
		return null;
	}

	private void AdjustScrollRectPosition(RectTransform target)
	{
	}

	private void HandleButtonSelected(UIButton button)
	{
	}

	private void HandleShuffleSelected(UIOptionShuffle shuffle)
	{
	}

	private void HandleButtonClicked()
	{
	}

	private void HandleLanguageChanged(int value)
	{
	}

	private void HandleResolutionChanged(int value)
	{
	}

	private void HandleWindowModeChanged(int offset)
	{
	}

	private void HandleMusicValueChanged(int value)
	{
	}

	private void HandleSFXValueChanged(int value)
	{
	}

	private void HandleMuteSound()
	{
	}

	private void CheckForMute()
	{
	}

	private string GetAudioButtonLabel(int value, out bool isKey)
	{
		isKey = default;
		return null;
	}

	private void HandleVibrationChanged()
	{
	}

	private void HandleBatteryChanged()
	{
	}

	private void HandleVSyncChanged()
	{
	}

	private void HandlePullControlsChanged()
	{
	}

	private void HandleExpoModeToggled()
	{
	}

	private void HandleExpoClearAndPlay()
	{
	}

	private void HandleAchievementsUIRequested()
	{
	}

	private void HandleClearDataRequested()
	{
	}

	private void HandleApplyChangesRequested()
	{
	}

	private void HandleLevelUnlockRequested()
	{
	}

	private void HandleReduceMotionAccessibility()
	{
	}

	private void HandleLVLTestRequested()
	{
	}

	protected void SetShuffleState(UIOptionShuffle shuffle, int value, int upBorder, int downBorder = 0)
	{
	}
}
