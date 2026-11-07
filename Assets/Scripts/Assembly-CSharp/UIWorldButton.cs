using LSTools;
using UnityEngine;
using UnityEngine.UI;
using System;using System.Collections.Generic;
public class UIWorldButton : UIGolfButton
{
	public readonly AEvent<WorldData> OnWorldRequested;

	[SerializeField]
	private Image m_Image;

	[SerializeField]
	private Image m_CrownImage;

	[SerializeField]
	private Sprite m_DefaultSprite;

	[SerializeField]
	private Sprite m_SelectedSprite;

	private new readonly AEventBinder m_Binder;

	private static Color UNLOCKED_COLOR;

	private static Color LOCKED_COLOR;

	public WorldData Data { get; private set; }

	public bool IsSelected { get; private set; }

	public bool IsUnlocked { get; private set; }

	public void SetWorld(WorldData data)
	{
	}

	private void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public void SetSelected(bool set)
	{
	}

	public void UpdateVisuals()
	{
	}

	protected override void HandleButtonClicked()
	{
		base.HandleButtonClicked();
		((AEvent<object>)(object)OnWorldRequested).Invoke((object)Data);
	}

	protected void HandleLevelUnlockEnabled()
	{
		UpdateVisuals();
	}

	private void HandleSaveLoaded()
	{
		UpdateVisuals();
	}
}
