using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UIGameInputView : UIInputView
{
	[SerializeField]
	private UIPaletteButton m_Button;

	[SerializeField]
	private CanvasGroup m_GamepadGroup;

	[SerializeField]
	private List<Image> m_GamepadIcons;

	private static Vector2 GAMEPAD_INTERACTABLE_RANGE = new Vector2(1f, 0.5f);

	private new readonly AEventBinder m_Binder = new AEventBinder();

	public UIPaletteButton Button
	{
		get
		{
			return m_Button;
		}
	}

	public void SetInteractable(bool set)
	{
		if (m_Button != null)
		{
			m_Button.SetInteractable(set);
		}
		if (m_GamepadGroup != null)
		{
			m_GamepadGroup.alpha = (set ? GAMEPAD_INTERACTABLE_RANGE.x : GAMEPAD_INTERACTABLE_RANGE.y);
		}
	}

	public virtual void SetPalette(WorldPaletteData palette)
	{
		if (palette == null)
		{
			return;
		}
		if (m_Button != null)
		{
			m_Button.SetPalette(palette);
		}
		if (m_GamepadIcons != null)
		{
			for (int i = 0; i < m_GamepadIcons.Count; i++)
			{
				if (m_GamepadIcons[i] != null)
				{
					m_GamepadIcons[i].color = palette.GamepadIconColor;
				}
			}
		}
	}
}
