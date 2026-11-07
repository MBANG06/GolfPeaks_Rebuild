using LSTools;
using UnityEngine;
using System;
public class UIGameDebugPanel : AUIPanel
{
	[SerializeField]
	private UIButton m_PrevLevelButton;

	[SerializeField]
	private UIButton m_NextLevelButton;

	private LevelManager m_LevelMgr;

	private LevelData m_TargetLevel;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public override void Initialize()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	private void HandleDebugEnabled()
	{
		Show();
	}

	private void HandleLevelLoaded(Level level)
	{
		LevelData prevLevel = m_LevelMgr.GetPrevLevel();
		bool interactable = prevLevel != null;
		m_PrevLevelButton.SetInteractable(interactable);
		LevelData nextLevel = m_LevelMgr.GetNextLevel();
		bool interactable2 = nextLevel != null;
		m_NextLevelButton.SetInteractable(interactable2);
	}

	private void HandlePrevLevelButtonClicked()
	{
		LevelData prevLevel = m_LevelMgr.GetPrevLevel();
		if (prevLevel != null)
		{
			LoadGameLevel(prevLevel);
		}
	}

	private void HandleNextLevelButtonClicked()
	{
		LevelData nextLevel = m_LevelMgr.GetNextLevel();
		if (nextLevel != null)
		{
			LoadGameLevel(nextLevel);
		}
	}

	private void LoadGameLevel(LevelData data)
	{
	}

	private void HandleLevelUnloaded()
	{
	}
}
