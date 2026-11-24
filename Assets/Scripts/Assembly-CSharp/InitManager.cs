using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InitManager : MonoBehaviour
{
	[SerializeField]
	private LevelData m_StartupLevel;

	private int m_GameServiceInitCounter;

	private const int GAME_SERVICE_INIT_ATTEMPTS = 5;

	private const float GAME_SERVICE_INIT_DELAY = 1f;

	private const string GAME_SCENE = "game";

	private const string MENU_SCENE = "menu";

	private void Start()
	{
		Initialize();
		CheckServiceInit();
	}

	private void Initialize()
	{
		GolfManager.Instance.Initialize();
	}

	private void CheckServiceInit()
	{
		bool loadFinished = GolfManager.Instance.Platform.CloudSaveManager.LoadFinished;
		if (!loadFinished && m_GameServiceInitCounter < GAME_SERVICE_INIT_ATTEMPTS)
		{
			m_GameServiceInitCounter++;
			StartCoroutine(DelayedServiceInitCheck());
			return;
		}
		LoadTargetScene();
	}

	private IEnumerator DelayedServiceInitCheck()
	{
		yield return new WaitForSeconds(GAME_SERVICE_INIT_DELAY);
		CheckServiceInit();
	}

	private void LoadTargetScene()
	{
		if (GolfManager.Instance.Save != null && !GolfManager.Instance.Save.IsSaveLoaded)
		{
			StartNewGame();
			return;
		}
		LoadMainMenu();
	}

	private void StartNewGame()
	{
		SceneManager.sceneLoaded += HandleGameSceneLoaded;
		SceneManager.LoadSceneAsync(GAME_SCENE);
	}

	private void HandleGameSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name != GAME_SCENE)
		{
			return;
		}
		SceneManager.sceneLoaded -= HandleGameSceneLoaded;
		GolfManager.Instance.Game.Flow.LoadLevel(m_StartupLevel, isRestarting: false, isFromMain: true);
	}

	private void LoadMainMenu()
	{
		SceneManager.sceneLoaded += HandleMenuSceneLoaded;
		SceneManager.LoadSceneAsync(MENU_SCENE);
	}

	private void HandleMenuSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name != MENU_SCENE)
		{
			return;
		}
		SceneManager.sceneLoaded -= HandleMenuSceneLoaded;
		GolfManager.Instance.Menu.Flow.HandleTransitionFromGame(null);
	}
}
