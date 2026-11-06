using LSTools;
using UnityEngine;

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

	public MenuUIManager UI => null;

	public MenuFlow Flow => null;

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

	private void HandleQuitRequested()
	{
	}
}
