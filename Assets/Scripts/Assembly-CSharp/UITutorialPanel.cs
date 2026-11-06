using LSTools;
using UnityEngine;

public class UITutorialPanel : AUIPanel
{
	public readonly AEvent OnCloseRequested;

	[SerializeField]
	private UITutorialWindow m_UndoPanel;

	private UIGameTouchPanel m_TouchPanel;

	private UIHandPanel m_HandPanel;

	private LevelManager m_LevelMgr;

	private UITutorialWindow m_CurrentWindow;

	private UITutorialWindow m_TargetWindowPrefab;

	private bool m_SpawnedWindow;

	private float m_WindowSpawnTimer;

	private float m_WindowShowTimer;

	private bool m_IsAiming;

	private const float WINDOW_SPAWN_DELAY = 1.3f;

	private const float WINDOW_SHOW_DELAY = 1.5f;

	public override void Initialize()
	{
	}

	protected override void Update()
	{
	}

	public void SetUndoPanelVisibility(bool set)
	{
	}

	public void RequestWindowSpawn(UITutorialWindow windowPrefab)
	{
	}

	private void SpawnTargetWindow()
	{
	}

	public void DespawnCurrentWindow()
	{
	}

	private void UpdateWindowSpawning()
	{
	}

	private void UpdateWindowHide()
	{
	}

	private void UpdateWindowHideAim()
	{
	}

	private void UpdateWindowHideSelection()
	{
	}

	private void UpdateWindowHideCardUsed()
	{
	}

	private void HandleLevelLoaded(Level level)
	{
	}

	private void HandleWindowCloseRequested()
	{
	}
}
