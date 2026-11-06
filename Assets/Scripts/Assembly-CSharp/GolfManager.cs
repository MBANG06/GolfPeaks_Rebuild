using System.Collections.Generic;
using LSTools;
using Rewired;

public class GolfManager : ASISingleton<GolfManager>
{
	public readonly AEvent OnDebugEnabled;

	public readonly AEvent OnDebugLevelUnlockEnabled;

	protected List<AModule> m_InitializedModules;

	private ControllerType m_LastControllerType;

	private readonly AEventBinder m_Binder;

	public const string MENU_SCENE_NAME = "menu";

	public const string GAME_SCENE_NAME = "game";

	public const string CREDITS_SCENE_NAME = "credits";

	private float DEBUG_ExpoTimer;

	private const float DEBUG_EXPO_DELAY = 300f;

	public SaveManager Save { get; private set; }

	public OptionsManager Options { get; private set; }

	public AchievementManager Achievements { get; private set; }

	public PlatformManager Platform { get; private set; }

	public LicenseManager License { get; private set; }

	public MenuManager Menu { get; private set; }

	public GameManager Game { get; private set; }

	public CreditsManager Credits { get; private set; }

	public AudioManager Audio { get; private set; }

	public VibrationsManager Vibrations { get; private set; }

	public new bool IsInitialized { get; private set; }

	public bool IsDebugActive { get; private set; }

	public bool IsHorizontal => false;

	public bool DEBUG_IsLevelUnlockActive { get; private set; }

	private void OnDestroy()
	{
	}

	public void RegisterMenu(MenuManager menu)
	{
	}

	public void RegisterGame(GameManager game)
	{
	}

	public void RegisterCredits(CreditsManager credits)
	{
	}

	public void RegisterAudio(AudioManager audio)
	{
	}

	public void ForceReinitialization()
	{
	}

	public new void Initialize()
	{
	}

	private void Update()
	{
	}

	private void DEBUG_UpdateExpoMode()
	{
	}

	public void DEBUG_ResetExpoModeTimer()
	{
	}

	public void DEBUG_ExpoModeClearAndPlay()
	{
	}

	public new void Uninitialize()
	{
	}

	private void HandleQuitRequested()
	{
	}

	private void InitializeLocalization()
	{
	}

	public void ClearSaveDataAndReloadGame()
	{
	}

	protected void AddModule(AModule module)
	{
	}

	private void RemoveModule(AModule module, bool isClearing = false)
	{
	}

	private void ClearModules()
	{
	}

	public static void PlaySFX(ESFXType type)
	{
	}

	public static void StopSFX(ESFXType type)
	{
	}

	public void DEBUG_SetActive()
	{
	}

	public void DEBUG_SetLevelUnlockActive()
	{
	}
}
