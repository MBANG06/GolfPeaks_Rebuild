using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class UILevelButtonsPanel : AUICarouselElement
{
	public readonly AEvent<UILevelButton> OnLevelButtonSelected;

	public readonly AEvent<UILevelButton> OnLevelButtonHovered;

	public readonly AEvent<LevelData> OnLevelRequested;

	[SerializeField]
	private UILevelButton m_ButtonTemplate;

	[SerializeField]
	private RectTransform m_ButtonDir;

	private Dictionary<LevelData, UILevelButton> m_ActiveButtons;

	private new readonly AEventBinder m_Binder;

	private void OnDestroy()
	{
	}

	public override void Initialize()
	{
	}

	public void LoadWorldLevels(LevelSelectData selectData, WorldData worldData)
	{
	}

	public UILevelButton GetLevelButton(LevelData level)
	{
		return null;
	}

	private void ClearList()
	{
	}

	private void HandleLevelButtonSelected(UIButton button)
	{
	}

	private void HandleLevelButtonHovered(UIButton button)
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
	}
}
