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

	public LevelManager LevelMgr => null;

	public GameFlow Flow => null;

	public CameraController Camera => null;

	public GameUIManager UI => null;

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
}
