using LSTools;
using UnityEngine.SceneManagement;
using System;using System.Collections.Generic;using UnityEngine;using UnityEngine.Events;
public class GameFlow : AFSMModule
{
	public AEvent OnLoadFinished;

	public AEvent OnUnloadFinished;

	private LevelData m_LevelData;

	private LoadState m_LoadState;

	private GameplayState m_GameplayState;

	private UnloadState m_UnloadState;

	protected override void HandleInitialization()
	{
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
	}

	private void HandleLoadFinished()
	{
	}

	public void UnloadLevel(bool isReloading)
	{
	}

	private void HandleUnloadFinished()
	{
	}

	private void HandleNextLevelRequested()
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
		LoadLevel(data, isRestarting: false, isFromMain: false);
	}

	private void HandleNextWorldRequested()
	{
	}

	private void HandleLevelSelectRequested()
	{
	}

	private void HandleMenuSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private void HandleCreditsRequested()
	{
	}
}
