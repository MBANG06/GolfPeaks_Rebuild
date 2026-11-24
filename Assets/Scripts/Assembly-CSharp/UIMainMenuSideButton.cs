using UnityEngine;
using UnityEngine.UI;
using System;using LSTools;
public class UIMainMenuSideButton : UIMainMenuButton
{
	[SerializeField]
	private Image m_TintOverlay;

	[SerializeField]
	private Image m_GamepadIcon;

	[SerializeField]
	private Image m_KeyboardIcon;

	[SerializeField]
	private Image m_Highlight;

	protected override void Awake()
	{
		base.Awake();
		SetHighlight(set: false);
	}

	public void SetData(UIMainMenuSideButtonData data)
	{
		if ((object)m_TintOverlay != null)
		{
			m_TintOverlay.color = data.Tint;
		}
		SetIcon(data.Icon);
		SetGamepad(data.Gamepad);
		SetKeyboard(data.Keyboard);
		bool flag = string.IsNullOrEmpty(data.LabelKey);
		if (!flag)
		{
			SetLabelText(data.LabelKey, isKey: true);
		}
		SetLabelActive(!flag);
	}

	public void SetHighlight(bool set)
	{
		if ((object)m_Highlight != null)
		{
			GameObject gameObject = m_Highlight.gameObject;
			gameObject.SetActive(set);
		}
	}

	public void SetGamepad(Sprite gamepadIcon)
	{
		if (m_GamepadIcon != null)
		{
			m_GamepadIcon.sprite = gamepadIcon;
		}
	}

	public void SetKeyboard(Sprite keyboardIcon)
	{
		if (m_KeyboardIcon != null)
		{
			m_KeyboardIcon.sprite = keyboardIcon;
		}
	}
}
