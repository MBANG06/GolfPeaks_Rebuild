using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;
using System;
public class UIGameInputView : UIInputView
{
	[SerializeField]
	private UIPaletteButton m_Button;

	[SerializeField]
	private CanvasGroup m_GamepadGroup;

	[SerializeField]
	private List<Image> m_GamepadIcons;

	private static Vector2 GAMEPAD_INTERACTABLE_RANGE;

	private new readonly AEventBinder m_Binder;

	public UIPaletteButton Button 	{
		get
		{
			return m_Button;
		}
	}

	public void SetInteractable(bool set)
	{
	}

	public void SetPalette(WorldPaletteData palette)
	{
	}
}
