using LSTools;
using UnityEngine;

public class GameManager : ASceneManager
{
	[SerializeField]
	private LevelManager m_LevelMgr;

	[SerializeField]
	private GameFlow m_Flow;

	[SerializeField]
	private CameraController m_Camera;

	[SerializeField]
	private GameUIManager m_UI;

	[SerializeField]
	private AudioManager m_Audio;

	public LevelManager LevelMgr 	{
		get
		{
			return m_LevelMgr;
		}
	}

	public GameFlow Flow 	{
		get
		{
			return m_Flow;
		}
	}

	public CameraController Camera 	{
		get
		{
			return m_Camera;
		}
	}

	public GameUIManager UI 	{
		get
		{
			return m_UI;
		}
	}

	private void Awake()
	{
		GolfManager.Instance.RegisterGame(this);
	}

	private void OnDestroy()
	{
		Uninitialize();
	}

	protected override void HandleInitialization()
	{
		GolfManager.Instance.RegisterAudio(m_Audio);
		AddModule(m_LevelMgr);
		AddModule(m_UI);
		AddModule(m_Flow);
		AddModule(m_Camera);
	}

	protected override void HandleUninitialization()
	{
	}
}
