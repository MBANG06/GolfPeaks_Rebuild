using System.Collections.Generic;
using LSTools;
using Rewired;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GolfManager : ASISingleton<GolfManager>
{
	public readonly AEvent OnDebugEnabled = new AEvent();

	public readonly AEvent OnDebugLevelUnlockEnabled = new AEvent();

	protected List<AModule> m_InitializedModules = new List<AModule>();

	private ControllerType m_LastControllerType = ControllerType.Mouse;

	private readonly AEventBinder m_Binder = new AEventBinder();

	public const string MENU_SCENE_NAME = "menu";

	public const string GAME_SCENE_NAME = "game";

	public const string CREDITS_SCENE_NAME = "credits";

	private float DEBUG_ExpoTimer;

	private const float DEBUG_EXPO_DELAY = 300f;

	public SaveManager Save { get; private set; }

	public OptionsManager Options { get; private set; }

	public BoosterManager Boosters { get; private set; }

	public AchievementManager Achievements { get; private set; }

	public PlatformManager Platform { get; private set; }

	public LicenseManager License { get; private set; }

	public MenuManager Menu { get; private set; }

	public GameManager Game { get; private set; }

	public CreditsManager Credits { get; private set; }

	public AudioManager Audio { get; private set; }

	public VibrationsManager Vibrations { get; private set; }

	[NonSerialized]
	private bool m_IsInitialized;

	private static bool s_ApplicationIsQuitting;

	public new bool IsInitialized
	{
		get
		{
			return m_IsInitialized;
		}
		private set
		{
			m_IsInitialized = value;
		}
	}

	public bool IsDebugActive { get; private set; }

	public bool IsHorizontal => PlatformManager.IsHorizontal;

	public bool DEBUG_IsLevelUnlockActive { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStaticState()
	{
		s_ApplicationIsQuitting = false;
		ResetQuittingFlag();
	}

	protected override void Awake()
	{
		s_ApplicationIsQuitting = false;
		base.Awake();
	}

	protected override void OnApplicationQuit()
	{
		s_ApplicationIsQuitting = true;
		base.OnApplicationQuit();
	}

	private void OnDestroy()
	{
		Uninitialize();
	}

	public void RegisterMenu(MenuManager menu)
	{
		Initialize();
		Platform?.RefreshEditorScreen();
		if (Menu != null)
		{
			Menu.Uninitialize();
		}
		m_Binder.Unbind();
		Menu = menu;
		if (menu != null)
		{
			m_Binder.Bind(Menu.OnQuitRequested, HandleQuitRequested);
			Menu.Initialize();
		}
	}

	public void RegisterGame(GameManager game)
	{
		Initialize();
		Platform?.RefreshEditorScreen();
		if (Game != null)
		{
			Game.Uninitialize();
		}
		Game = game;
		if (game != null)
		{
			Game.Initialize();
		}
	}

	public void RegisterCredits(CreditsManager credits)
	{
		Initialize();
		Platform?.RefreshEditorScreen();
		if (Credits != null)
		{
			Credits.Uninitialize();
		}
		Credits = credits;
		if (credits != null)
		{
			Credits.Initialize();
		}
	}

	public void RegisterAudio(AudioManager audio)
	{
		if (Audio != null)
		{
			Audio.Uninitialize();
		}
		Audio = audio;
		if (audio != null)
		{
			Audio.Initialize();
		}
	}

	public void ForceReinitialization()
	{
		IsInitialized = false;
		Scene activeScene = SceneManager.GetActiveScene();
		SceneManager.LoadScene(activeScene.buildIndex);
	}

	public new void Initialize()
	{
		Debug.Log("Golf Manager Initialize " + IsInitialized);
		if (IsInitialized)
		{
			return;
		}
		InitializeLocalization();
		GameObject gameObject = new GameObject("Platform");
		Platform = gameObject.AddComponent<PlatformManager>();
		Platform.transform.SetParent(base.transform);
		Platform.Initialize();
		GameObject vibObj = new GameObject("Vibrations");
		Vibrations = vibObj.AddComponent<VibrationsManager>();
		Vibrations.transform.SetParent(base.transform);
		Vibrations.Initialize();
		Save = new SaveManager();
		Options = new OptionsManager(Save);
		Boosters = new BoosterManager(Save);
		Achievements = new AchievementManager(Save, Boosters);
		Achievements.SyncWithSaveData();
		License = new LicenseManager(Save);
		IsInitialized = true;
	}

	private void Update()
	{
		if (IsInitialized)
		{
			ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
			if (lastActiveControllerType != m_LastControllerType)
			{
				bool showCursor = lastActiveControllerType != ControllerType.Joystick;
				Cursor.lockState = (showCursor ? CursorLockMode.None : CursorLockMode.Locked);
				Cursor.visible = showCursor;
			}
			m_LastControllerType = lastActiveControllerType;
		}
	}

	private void DEBUG_UpdateExpoMode()
	{
	}

	public void DEBUG_ResetExpoModeTimer()
	{
		DEBUG_ExpoTimer = 0f;
	}

	public void DEBUG_ExpoModeClearAndPlay()
	{
	}

	public new void Uninitialize()
	{
		if (IsInitialized)
		{
			ClearModules();
			Achievements?.Uninitialize();
			Save.Uninitialize();
			IsInitialized = false;
		}
	}

	private void HandleQuitRequested()
	{
		Uninitialize();
		Application.Quit();
	}

	private void InitializeLocalization()
	{
		LocalizationManager.Read("Assets/Resources/Localization");
	}

	public void ClearSaveDataAndReloadGame()
	{
		Save.ClearSaveData();
		ForceReinitialization();
	}

	protected void AddModule(AModule module)
	{
		if (module != null)
		{
			module.Initialize();
			m_InitializedModules.Add(module);
		}
	}

	private void RemoveModule(AModule module, bool isClearing = false)
	{
		if (module != null)
		{
			module.Uninitialize();
			if (!isClearing)
			{
				m_InitializedModules.Remove(module);
			}
		}
	}

	private void ClearModules()
	{
		for (int i = m_InitializedModules.Count - 1; i >= 0; i--)
		{
			AModule module = m_InitializedModules[i];
			if (module != null)
			{
				RemoveModule(module, true);
			}
		}
		m_InitializedModules.Clear();
	}

	public static void PlaySFX(ESFXType type)
	{
		if (s_ApplicationIsQuitting)
		{
			return;
		}
		if (Instance != null && Instance.Audio != null)
		{
			Instance.Audio.PlaySFX(type);
		}
	}

	public static void StopSFX(ESFXType type)
	{
		if (s_ApplicationIsQuitting)
		{
			return;
		}
		if (Instance != null && Instance.Audio != null)
		{
			Instance.Audio.StopSFX(type);
		}
	}

	public void DEBUG_SetActive()
	{
		IsDebugActive = true;
		OnDebugEnabled.Invoke();
	}

	public void DEBUG_SetLevelUnlockActive()
	{
		DEBUG_IsLevelUnlockActive = true;
		OnDebugLevelUnlockEnabled.Invoke();
	}
}
