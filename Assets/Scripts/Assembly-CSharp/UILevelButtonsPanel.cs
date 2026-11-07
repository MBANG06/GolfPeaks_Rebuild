using System.Collections.Generic;
using LSTools;
using UnityEngine;
using System;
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
		m_Binder.Unbind();
	}

	public override void Initialize()
	{
		base.Initialize();
		GameObject gameObject = m_ButtonTemplate.gameObject;
		gameObject.SetActive(value: false);
	}

	public void LoadWorldLevels(LevelSelectData selectData, WorldData worldData)
	{
	}

	public UILevelButton GetLevelButton(LevelData level)
	{
		if (m_ActiveButtons != null)
		{
			if (!((Dictionary<object, object>)(object)m_ActiveButtons).ContainsKey((object)level))
			{
				return null;
			}
			if (m_ActiveButtons != null)
			{
				return (UILevelButton)((Dictionary<object, object>)(object)m_ActiveButtons)[(object)level];
			}
		}
		return (UILevelButton)(object)new NullReferenceException();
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
		GolfManager.PlaySFX(ESFXType.LevelButtonClick);
		((AEvent<object>)(object)OnLevelRequested).Invoke((object)data);
	}
}
