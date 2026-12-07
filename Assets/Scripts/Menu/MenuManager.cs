using LSTools;
using UnityEngine;
using System;
public class MenuManager : ASceneManager
{
	public readonly AEvent OnQuitRequested;

	[SerializeField]
	private MenuUIManager m_UI;

	[SerializeField]
	private MenuFlow m_Flow;

	[SerializeField]
	private AudioManager m_Audio;

	private readonly AEventBinder m_Binder;

	public MenuUIManager UI 	{
		get
		{
			return m_UI;
		}
	}

	public MenuFlow Flow 	{
		get
		{
			return m_Flow;
		}
	}

	public AudioManager Audio 	{
		get
		{
			return m_Audio;
		}
	}

	public MenuManager()
	{
		OnQuitRequested = new AEvent();
		m_Binder = new AEventBinder();
	}

	private void Awake()
	{
		GolfManager.Instance.RegisterMenu(this);
	}

	private void OnDestroy()
	{
		Uninitialize();
		m_Binder.Unbind();
	}

	protected override void HandleInitialization()
	{
		GolfManager.Instance.RegisterAudio(m_Audio);
		AddModule(m_UI);
		AddModule(m_Flow);
		if (m_Flow != null)
		{
			m_Binder.Bind(m_Flow.OnQuitRequested, HandleQuitRequested);
		}
	}

	protected override void HandleUninitialization()
	{
	}

	private void HandleQuitRequested()
	{
		OnQuitRequested.Invoke();
	}
}
