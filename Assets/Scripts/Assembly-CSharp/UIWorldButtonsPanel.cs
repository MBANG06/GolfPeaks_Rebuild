using System.Collections.Generic;
using LSTools;
using UnityEngine;
using System;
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
		m_Binder.Unbind();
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
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX((ESFXType)touchCount);
		}
	}

	private void HandleWorldRequested(WorldData data)
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		RequestWorld(data);
	}

	private void HandleLeftArrowClicked()
	{
		OnPrevWorldRequested.Invoke();
	}

	private void HandleRightArrowClicked()
	{
		OnNextWorldRequested.Invoke();
	}
}
