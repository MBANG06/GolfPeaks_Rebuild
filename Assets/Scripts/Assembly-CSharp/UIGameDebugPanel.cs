using LSTools;
using UnityEngine;

public class UIGameDebugPanel : AUIPanel
{
	[SerializeField]
	private UIButton m_PrevLevelButton;

	[SerializeField]
	private UIButton m_NextLevelButton;

	private LevelManager m_LevelMgr;

	private LevelData m_TargetLevel;

	protected override bool m_InitializeVisible => false;

	public override void Initialize()
	{
	}

	protected override void Update()
	{
	}

	private void HandleDebugEnabled()
	{
	}

	private void HandleLevelLoaded(Level level)
	{
	}

	private void HandlePrevLevelButtonClicked()
	{
	}

	private void HandleNextLevelButtonClicked()
	{
	}

	private void LoadGameLevel(LevelData data)
	{
	}

	private void HandleLevelUnloaded()
	{
	}
}
