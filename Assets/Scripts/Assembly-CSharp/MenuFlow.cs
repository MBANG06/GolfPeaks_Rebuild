using System;
using LSTools;
using Rewired;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
public class MenuFlow : AFSMModule
{
	public readonly AEvent OnQuitRequested;

	private MenuGameTransitionState m_GameTransitionState;

	private MenuLevelSelectState m_LevelSelectState;

	private MenuOptionsState m_OptionsState;

	private MenuOtherGamesState m_OtherGamesState;

	private MenuQuitConfirmState m_QuitConfirmState;

	private readonly AEventBinder m_StateBinder;

	public LevelData TargetLevel { get; private set; }

	protected override void HandleInitialization()
	{
		base.HandleInitialization();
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
	}

	private void UpdateAchievementMenuInput(Player player)
	{
	}

	private void ShowLevelSelect()
	{
	}

	private void ShowOptions()
	{
	}

	private void ShowCredits()
	{
	}

	private void HandleAchievementMenuRequested()
	{
	}

	private void HandleOtherGamesRequested()
	{
	}

	private void HandleQuitPopupRequested()
	{
	}

	private void HandleQuitGameRequested()
	{
		OnQuitRequested.Invoke();
	}

	public void HandleTransitionFromGame(LevelData data)
	{
	}

	private void HandleTransitionFromGameFinished()
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
	}

	private void ShowTransition(bool isShowing, Action callback, Color col)
	{
	}

	private void ShowTransition(bool isShowing, Action callback)
	{
	}

	private void HandleTransitionToGameFinished()
	{
	}

	private void HandleGameSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private void HandleTransitionToCreditsFinished()
	{
	}

	public void HandleTransitionFromCredits()
	{
	}

	private void HandleTransitionFromCreditsFinished()
	{
	}
}
