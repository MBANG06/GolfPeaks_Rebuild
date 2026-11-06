using System;
using LSTools;
using UnityEngine;
using UnityEngine.SceneManagement;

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

	public CreditsUIManager UI => null;

	public AudioManager Audio => null;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	protected override void HandleInitialization()
	{
	}

	protected override void HandleUninitialization()
	{
	}

	private void HandleLevelRequested(LevelData level)
	{
	}

	private void HandleGameSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private void HandleBackRequested()
	{
	}

	private void HandleMenuSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}
}
