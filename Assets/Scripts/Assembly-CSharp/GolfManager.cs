using System.Collections.Generic;
using LSTools;
using Rewired;
using System;using UnityEngine;using UnityEngine.SceneManagement;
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
		Uninitialize();
	}

	public void RegisterMenu(MenuManager menu)
	{
	}

	public void RegisterGame(GameManager game)
	{
		Initialize();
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
		Scene scene = default;
		int buildIndex = scene.buildIndex;
		SceneManager.LoadScene(buildIndex);
	}

	public new void Initialize()
	{
	}

	private void Update()
	{
		//IL_0040: Expected Obj, but got I4
		if (~(IsInitialized ? 1u : 0u) == 0)
		{
			ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
			if (lastActiveControllerType != m_LastControllerType)
			{
				object obj = lastActiveControllerType - 1;
				bool flag = obj == null;
				CursorLockMode lockState = ((!flag) ? CursorLockMode.Locked : CursorLockMode.None);
				Cursor.lockState = lockState;
				Cursor.visible = flag;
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
		if (~(IsInitialized ? 1u : 0u) == 0)
		{
			ClearModules();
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
	}

	public void ClearSaveDataAndReloadGame()
	{
		Save.ClearSaveData();
		ForceReinitialization();
	}

	protected void AddModule(AModule module)
	{
	}

	private void RemoveModule(AModule module, bool isClearing = false)
	{
		if (module != null)
		{
			module.Uninitialize();
			if (!isClearing)
			{
				bool flag = ((List<object>)(object)m_InitializedModules).Remove((object)module);
			}
		}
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
		IsDebugActive = true;
		OnDebugEnabled.Invoke();
	}

	public void DEBUG_SetLevelUnlockActive()
	{
		DEBUG_IsLevelUnlockActive = true;
		OnDebugLevelUnlockEnabled.Invoke();
	}
}
