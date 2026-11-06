using UnityEngine;
using UnityEngine.UI;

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
	}

	public void SetData(UIMainMenuSideButtonData data)
	{
	}

	public void SetHighlight(bool set)
	{
	}

	public void SetGamepad(Sprite gamepadIcon)
	{
	}

	public void SetKeyboard(Sprite keyboardIcon)
	{
	}
}
