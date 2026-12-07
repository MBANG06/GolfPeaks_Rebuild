using System;
using LSTools;
using Rewired;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuFlow : AFSMModule
{
	public readonly AEvent OnQuitRequested;

	private MenuGameTransitionState m_GameTransitionState;

	private MenuLevelSelectState m_LevelSelectState;

	private MenuOptionsState m_OptionsState;

	private MenuAchievementsState m_AchievementsState;

	private MenuQuitConfirmState m_QuitConfirmState;

	private readonly AEventBinder m_StateBinder;

	private bool m_IsQuitting;

	public LevelData TargetLevel
	{
		get;
		private set;
	}

	private const string GAME_SCENE = "game";

	private const string CREDITS_SCENE = "credits";

	protected override void HandleInitialization()
	{
		base.HandleInitialization();
		m_IsQuitting = false;
		InitializeStates();
		ShowLevelSelect();
	}

	protected override void Update()
	{
		base.Update();
		UpdateInput();
	}

	protected override void HandleUninitialization()
	{
		m_StateBinder.Unbind();
		base.HandleUninitialization();
	}

	private void InitializeStates()
	{
		m_LevelSelectState = new MenuLevelSelectState();
		FSM.AddState(m_LevelSelectState);
		m_OptionsState = new MenuOptionsState();
		FSM.AddState(m_OptionsState);
		m_AchievementsState = new MenuAchievementsState();
		FSM.AddState(m_AchievementsState);
		m_GameTransitionState = new MenuGameTransitionState();
		FSM.AddState(m_GameTransitionState);
		m_QuitConfirmState = new MenuQuitConfirmState();
		FSM.AddState(m_QuitConfirmState);
		AUIMainMenuPanel currentPanel = GolfManager.Instance.Menu.UI.CurrentPanel;
		if (currentPanel != null)
		{
			m_Binder.Bind(currentPanel.OnLevelSelectRequested, ShowLevelSelect);
			m_Binder.Bind(currentPanel.OnOptionsRequested, ShowOptions);
			m_Binder.Bind(currentPanel.OnCreditsRequested, ShowCredits);
			m_Binder.Bind(currentPanel.OnAchievementMenuRequested, HandleAchievementMenuRequested);
			UIMainMenuHorizontalPanel horizontalPanel = currentPanel as UIMainMenuHorizontalPanel;
			if (horizontalPanel != null)
			{
				m_Binder.Bind(horizontalPanel.OnQuitRequested, HandleQuitPopupRequested);
			}
		}
	}

	private void UpdateInput()
	{
		ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
		if (lastActiveControllerType != ControllerType.Custom)
		{
			Player rewiredPlayer = InputManager.GetRewiredPlayer();
			UpdateCreditsInput(rewiredPlayer);
			UpdateAchievementMenuInput(rewiredPlayer);
		}
	}

	private void UpdateCreditsInput(Player player)
	{
		if (player == null)
		{
			return;
		}
		int stateId = FSM.CurrentStateId;
		if (stateId != (int)EGameStateID.MenuLevelSelect && stateId != (int)EGameStateID.MenuOptions && stateId != (int)EGameStateID.MenuAchievements)
		{
			return;
		}
		if (stateId == (int)EGameStateID.MenuOptions && m_OptionsState != null && m_OptionsState.FSM.GetCurrentState() != null)
		{
			return;
		}
		if (!player.GetButtonDown("act_Y") && !player.GetButtonDown("key_2"))
		{
			return;
		}
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		ShowCredits();
	}

	private void UpdateAchievementMenuInput(Player player)
	{
		if (player == null)
		{
			return;
		}
		int stateId = FSM.CurrentStateId;
		if (stateId != (int)EGameStateID.MenuLevelSelect && stateId != (int)EGameStateID.MenuOptions && stateId != (int)EGameStateID.MenuAchievements)
		{
			return;
		}
		if (stateId == (int)EGameStateID.MenuOptions && m_OptionsState != null && m_OptionsState.FSM.GetCurrentState() != null)
		{
			return;
		}
		if (!player.GetButtonDown("act_Select") && !player.GetButtonDown("key_3"))
		{
			return;
		}
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		HandleAchievementMenuRequested();
	}

	private void ShowLevelSelect()
	{
		m_StateBinder.Unbind();
		m_StateBinder.Bind(m_LevelSelectState.OnLevelRequested, HandleLevelRequested);
		m_StateBinder.Bind(m_LevelSelectState.OnOptionsRequested, ShowOptions);
		m_StateBinder.Bind(m_LevelSelectState.OnQuitRequested, HandleQuitPopupRequested);
		FSM.TransitionTo(m_LevelSelectState);
	}

	private void ShowOptions()
	{
		m_StateBinder.Unbind();
		m_StateBinder.Bind(m_OptionsState.OnLevelSelectRequested, ShowLevelSelect);
		m_StateBinder.Bind(m_OptionsState.OnQuitRequested, HandleQuitPopupRequested);
		FSM.TransitionTo(m_OptionsState);
	}

	private void ShowAchievements()
	{
		m_StateBinder.Unbind();
		m_StateBinder.Bind(m_AchievementsState.OnLevelSelectRequested, ShowLevelSelect);
		m_StateBinder.Bind(m_AchievementsState.OnOptionsRequested, ShowOptions);
		m_StateBinder.Bind(m_AchievementsState.OnQuitRequested, HandleQuitPopupRequested);
		FSM.TransitionTo(m_AchievementsState);
	}

	public void ShowAchievementsFromExternal()
	{
		ShowAchievements();
	}

	private void ShowCredits()
	{
		TargetLevel = null;
		m_StateBinder.Unbind();
		ShowTransition(isShowing: true, HandleTransitionToCreditsFinished, CreditsUIManager.TRANSITION_COLOR);
	}

	private void HandleAchievementMenuRequested()
	{
		if (FSM.CurrentStateId == (int)EGameStateID.MenuAchievements)
		{
			ShowLevelSelect();
		}
		else
		{
			ShowAchievements();
		}
	}

	private void HandleQuitPopupRequested()
	{
		if (FSM.CurrentStateId == (int)EGameStateID.MenuQuitConfirm)
		{
			return;
		}
		m_StateBinder.Unbind();
		m_StateBinder.Bind(m_QuitConfirmState.OnYesRequested, HandleQuitGameRequested);
		Action callback = GetReturnStateCallback();
		m_StateBinder.Bind(m_QuitConfirmState.OnNoRequested, callback);
		FSM.TransitionTo(m_QuitConfirmState);
	}

	private Action GetReturnStateCallback()
	{
		if (FSM.CurrentStateId == (int)EGameStateID.MenuOptions)
		{
			return ShowOptions;
		}
		if (FSM.CurrentStateId == (int)EGameStateID.MenuAchievements)
		{
			return ShowAchievements;
		}
		return ShowLevelSelect;
	}

	private void HandleQuitGameRequested()
	{
		if (m_IsQuitting)
		{
			return;
		}
		m_IsQuitting = true;
		m_Binder.Unbind();
		m_StateBinder.Unbind();
		FSM.Reset();
		OnQuitRequested.Invoke();
	}

	public void HandleTransitionFromGame(LevelData data)
	{
		TargetLevel = data;
		ShowLevelSelect();
		ShowTransition(isShowing: false, HandleTransitionFromGameFinished);
	}

	private void HandleTransitionFromGameFinished()
	{
		ShowLevelSelect();
		m_LevelSelectState.SetShouldHidePanel(true);
		m_OptionsState.SetShouldHidePanel(true);
		m_AchievementsState.SetShouldHidePanel(true);
	}

	private void HandleLevelRequested(LevelData data)
	{
		TargetLevel = data;
		ShowTransition(isShowing: true, HandleTransitionToGameFinished);
	}

	private void ShowTransition(bool isShowing, Action callback, Color col)
	{
		ShowTransition(isShowing, callback);
		m_GameTransitionState.SetPanelColor(col);
	}

	private void ShowTransition(bool isShowing, Action callback)
	{
		m_StateBinder.Unbind();
		m_StateBinder.Bind(m_GameTransitionState.OnFinished, callback);
		m_LevelSelectState.SetShouldHidePanel(false);
		m_OptionsState.SetShouldHidePanel(false);
		m_AchievementsState.SetShouldHidePanel(false);
		m_GameTransitionState.SetShow(isShowing);
		FSM.TransitionTo(m_GameTransitionState);
	}

	private void HandleTransitionToGameFinished()
	{
		m_Binder.Unbind();
		m_StateBinder.Unbind();
		FSM.Reset();
		SceneManager.sceneLoaded += HandleGameSceneLoaded;
		SceneManager.LoadSceneAsync(GAME_SCENE);
	}

	private void HandleGameSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == GAME_SCENE)
		{
			SceneManager.sceneLoaded -= HandleGameSceneLoaded;
			GolfManager.Instance.Game.Flow.LoadLevel(TargetLevel, isRestarting: false, isFromMain: true);
		}
	}

	private void HandleTransitionToCreditsFinished()
	{
		m_Binder.Unbind();
		m_StateBinder.Unbind();
		FSM.Reset();
		SceneManager.LoadSceneAsync(CREDITS_SCENE);
	}

	public void HandleTransitionFromCredits()
	{
		ShowLevelSelect();
		ShowTransition(isShowing: false, HandleTransitionFromCreditsFinished, CreditsUIManager.TRANSITION_COLOR);
	}

	private void HandleTransitionFromCreditsFinished()
	{
		ShowLevelSelect();
		m_LevelSelectState.SetShouldHidePanel(true);
		m_OptionsState.SetShouldHidePanel(true);
		m_AchievementsState.SetShouldHidePanel(true);
	}

	public MenuFlow()
	{
		OnQuitRequested = new AEvent();
		m_StateBinder = new AEventBinder();
	}
}
