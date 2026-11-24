using LSTools;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : AFSMModule
{
	public AEvent OnLoadFinished;

	public AEvent OnUnloadFinished;

	private LevelData m_LevelData;

	private LoadState m_LoadState;

	private GameplayState m_GameplayState;

	private UnloadState m_UnloadState;

	private const string MENU_SCENE = "menu";

	private const string CREDITS_SCENE = "credits";

	protected override void HandleInitialization()
	{
		base.HandleInitialization();
		m_LoadState = new LoadState();
		FSM.AddState(m_LoadState);
		m_GameplayState = new GameplayState();
		FSM.AddState(m_GameplayState);
		m_UnloadState = new UnloadState();
		FSM.AddState(m_UnloadState);
	}

	public void SetLevelData(LevelData data)
	{
		m_LevelData = data;
	}

	public void ReloadLevel()
	{
		LoadLevel(m_LevelData, isRestarting: true, isFromMain: false);
	}

	public void LoadLevel(LevelData data, bool isRestarting, bool isFromMain)
	{
		if (FSM.GetCurrentState() == m_GameplayState)
		{
			UnloadLevel(isRestarting);
		}
		if (data != null)
		{
			m_LevelData = data;
		}
		m_LoadState.SetLevelData(m_LevelData, isRestarting, isFromMain);
		m_Binder.Bind(m_LoadState.OnLoadFinished, HandleLoadFinished);
		FSM.TransitionTo(m_LoadState);
	}

	private void HandleLoadFinished()
	{
		m_Binder.Unbind(m_LoadState.OnLoadFinished, HandleLoadFinished);
		m_Binder.Bind(m_GameplayState.OnRestartRequested, ReloadLevel);
		m_Binder.Bind(m_GameplayState.OnNextLevelRequested, HandleNextLevelRequested);
		m_Binder.Bind(m_GameplayState.OnLevelRequested, HandleLevelRequested);
		m_Binder.Bind(m_GameplayState.OnNextWorldRequested, HandleNextWorldRequested);
		m_Binder.Bind(m_GameplayState.OnLevelSelectRequested, HandleLevelSelectRequested);
		m_Binder.Bind(m_GameplayState.OnCreditsRequested, HandleCreditsRequested);
		FSM.TransitionTo(m_GameplayState);
		OnLoadFinished.Invoke();
	}

	public void UnloadLevel(bool isReloading)
	{
		m_UnloadState.SetReloading(isReloading);
		m_Binder.Unbind(m_GameplayState.OnRestartRequested, ReloadLevel);
		m_Binder.Unbind(m_GameplayState.OnNextLevelRequested, HandleNextLevelRequested);
		m_Binder.Unbind(m_GameplayState.OnLevelRequested, HandleLevelRequested);
		m_Binder.Unbind(m_GameplayState.OnNextWorldRequested, HandleNextWorldRequested);
		m_Binder.Unbind(m_GameplayState.OnLevelSelectRequested, HandleLevelSelectRequested);
		m_Binder.Unbind(m_GameplayState.OnCreditsRequested, HandleCreditsRequested);
		m_Binder.Bind(m_UnloadState.OnUnloadFinished, HandleUnloadFinished);
		FSM.TransitionTo(m_UnloadState);
	}

	private void HandleUnloadFinished()
	{
		m_Binder.Unbind(m_UnloadState.OnUnloadFinished, HandleUnloadFinished);
		FSM.Reset();
		OnUnloadFinished.Invoke();
	}

	private void HandleNextLevelRequested()
	{
		LoadLevel(GolfManager.Instance.Game.LevelMgr.GetNextLevel(), isRestarting: false, isFromMain: false);
	}

	private void HandleLevelRequested(LevelData data)
	{
		LoadLevel(data, isRestarting: false, isFromMain: false);
	}

	private void HandleNextWorldRequested()
	{
		LevelManager levelMgr = GolfManager.Instance.Game.LevelMgr;
		if (levelMgr != null && levelMgr.CurrentLevel != null && levelMgr.CurrentLevel.Data != null && levelMgr.CurrentLevel.Data.ParentWorld != null)
		{
			WorldData nextWorld = levelMgr.GetNextWorld(levelMgr.CurrentLevel.Data.ParentWorld);
			if (nextWorld != null && nextWorld.Levels.Count >= 1)
			{
				LoadLevel(nextWorld.Levels[0], isRestarting: false, isFromMain: false);
			}
		}
	}

	private void HandleLevelSelectRequested()
	{
		SceneManager.sceneLoaded += HandleMenuSceneLoaded;
		SceneManager.LoadSceneAsync(MENU_SCENE);
	}

	private void HandleMenuSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		SceneManager.sceneLoaded -= HandleMenuSceneLoaded;
		GolfManager.Instance.Menu.Flow.HandleTransitionFromGame(m_LevelData);
	}

	private void HandleCreditsRequested()
	{
		Uninitialize();
		SceneManager.LoadSceneAsync(CREDITS_SCENE);
	}

	public GameFlow()
	{
		OnLoadFinished = new AEvent();
		OnUnloadFinished = new AEvent();
	}
}

