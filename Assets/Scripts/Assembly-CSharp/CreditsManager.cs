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
			return (AudioManager)(object)this;
		}
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
		Uninitialize();
		m_Binder.Unbind();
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
