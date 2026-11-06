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

	private MenuOtherGamesState m_OtherGamesState;

	private MenuQuitConfirmState m_QuitConfirmState;

	private readonly AEventBinder m_StateBinder;

	public LevelData TargetLevel { get; private set; }

	protected override void HandleInitialization()
	{
	}

	protected override void Update()
	{
	}

	protected override void HandleUninitialization()
	{
	}

	private void InitializeStates()
	{
	}

	private void UpdateInput()
	{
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
