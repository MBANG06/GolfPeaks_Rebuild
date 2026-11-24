using System;
using LSTools;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
public class CreditsManager : ASceneManager
{
	public readonly AEvent OnBackRequested;

	[SerializeField]
	private CreditsUIManager m_UI;

	[SerializeField]
	private AudioManager m_Audio;

	[NonSerialized]
	private LevelData m_TargetLevel;

	private readonly AEventBinder m_Binder;

	public CreditsUIManager UI 	{
		get
		{
			return m_UI;
		}
	}

	public AudioManager Audio 	{
		get
		{
			return m_Audio;
		}
	}

	private void Awake()
	{
		GolfManager.Instance.RegisterCredits(this);
	}

	private void OnDestroy()
	{
		Uninitialize();
		m_Binder.Unbind();
	}

	protected override void HandleInitialization()
	{
		GolfManager.Instance.RegisterAudio(m_Audio);
		if (m_UI != null)
		{
			m_Binder.Bind(m_UI.OnCreditsLevelTransitionFinished, HandleLevelRequested);
			m_Binder.Bind(m_UI.OnBackRequested, HandleBackRequested);
			AddModule(m_UI);
		}
	}

	protected override void HandleUninitialization()
	{
	}

	private void HandleLevelRequested(LevelData level)
	{
		if (level != null)
		{
			m_TargetLevel = level;
			SceneManager.sceneLoaded += HandleGameSceneLoaded;
			SceneManager.LoadSceneAsync("game");
		}
	}

	private void HandleGameSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == "game")
		{
			SceneManager.sceneLoaded -= HandleGameSceneLoaded;
			GolfManager.Instance.Game.Flow.LoadLevel(m_TargetLevel, isRestarting: false, isFromMain: true);
		}
	}

	private void HandleBackRequested()
	{
		SceneManager.sceneLoaded += HandleMenuSceneLoaded;
		SceneManager.LoadSceneAsync("menu");
	}

	private void HandleMenuSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == "menu")
		{
			SceneManager.sceneLoaded -= HandleMenuSceneLoaded;
			GolfManager.Instance.Menu.Flow.HandleTransitionFromCredits();
		}
	}

	public CreditsManager()
	{
		OnBackRequested = new AEvent();
		m_Binder = new AEventBinder();
	}
}
