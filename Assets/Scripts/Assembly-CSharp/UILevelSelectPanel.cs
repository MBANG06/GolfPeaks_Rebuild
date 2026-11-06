using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class UILevelSelectPanel : AUIPanel
{
	public readonly AEvent<LevelData> OnLevelRequested;

	[SerializeField]
	private LevelSelectData m_Data;

	[SerializeField]
	[Space]
	protected UILevelCompletionCounter m_Counter;

	[SerializeField]
	private UIWorldButtonsPanel m_WorldSelectPanel;

	[SerializeField]
	private UICarousel m_WorldCarousel;

	[SerializeField]
	private UILevelButtonsPanel m_LevelButtonsPanelTemplate;

	private Dictionary<WorldData, UILevelButtonsPanel> m_Panels;

	protected override bool m_InitializeVisible => false;

	public UILevelButton SelectedLevelButton { get; private set; }

	protected override void Awake()
	{
	}

	public override void Initialize()
	{
	}

	public override void Uninitialize()
	{
	}

	protected override void HandleShow()
	{
	}

	public UILevelButton GetLevelButton(LevelData level)
	{
		return null;
	}

	private void SpawnLevelButtonsPanel(WorldData worldData)
	{
	}

	public void SelectNextWorld(bool resetSelection)
	{
	}

	public void SelectPrevWorld(bool resetSelection)
	{
	}

	private int GetSelectedLevelButtonIndex()
	{
		return 0;
	}

	public void ResetNavigation()
	{
	}

	public void ClearNavigation()
	{
	}

	private int SelectWorldOffset(int offset)
	{
		return 0;
	}

	private int SelectWorldFromPos(float newPos, bool callback)
	{
		return 0;
	}

	private void SelectLevelButton(LevelData level)
	{
	}

	private void HandleLevelButtonSelected(UILevelButton button)
	{
	}

	private void HandleLevelButtonHovered(UILevelButton button)
	{
	}

	private void HandleDragPositionUpdated(float newPos)
	{
	}

	private void HandleDragFinished()
	{
	}

	private void HandleWorldRequested(WorldData worldData)
	{
	}

	private void HandlePrevWorldRequested()
	{
	}

	private void HandleNextWorldRequested()
	{
	}

	private void RequestWorldOffset(int offset)
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
	}
}
