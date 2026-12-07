using LSTools;
using TMPro;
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

	[SerializeField]
	private GameObject m_BadgeRoot;

	[SerializeField]
	private TMP_Text m_BadgeText;

	protected override void Awake()
	{
		base.Awake();
		SetHighlight(set: false);
		SetBadgeCount(0);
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

	public void SetBadgeCount(int count)
	{
		if (m_BadgeRoot != null)
		{
			m_BadgeRoot.SetActive(count > 0);
		}
		if (m_BadgeText != null && count > 0)
		{
			m_BadgeText.text = count > 99 ? "99+" : count.ToString();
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
