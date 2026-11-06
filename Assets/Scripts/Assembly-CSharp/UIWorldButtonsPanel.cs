using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class UIWorldButtonsPanel : AUIBehaviour
{
	public readonly AEvent<WorldData> OnWorldRequested;

	public readonly AEvent OnPrevWorldRequested;

	public readonly AEvent OnNextWorldRequested;

	[SerializeField]
	private UIWorldButton m_ButtonTemplate;

	[SerializeField]
	private RectTransform m_ButtonDir;

	[Space]
	[SerializeField]
	private UIButton m_LeftArrowButton;

	[SerializeField]
	private UIButton m_RightArrowButton;

	private List<UIWorldButton> m_InstantiatedButtons;

	private new readonly AEventBinder m_Binder;

	public WorldData CurrentWorld { get; private set; }

	private void OnDestroy()
	{
	}

	public override void Initialize()
	{
	}

	public void LoadWorlds(LevelSelectData data)
	{
	}

	public void RequestWorld(WorldData data, bool callback = true)
	{
	}

	private void ClearList()
	{
	}

	private void HandleWorldButtonSelected(UIButton button)
	{
	}

	private void HandleWorldRequested(WorldData data)
	{
	}

	private void HandleLeftArrowClicked()
	{
	}

	private void HandleRightArrowClicked()
	{
	}
}
