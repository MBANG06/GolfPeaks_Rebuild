using UnityEngine;
using UnityEngine.UI;

public class UIMainMenuButton : UIGolfButton
{
	[SerializeField]
	private LocalizedTMP_Text m_Label;

	[SerializeField]
	private Image m_Icon;

	[SerializeField]
	private Image m_SelectionBG;

	public virtual void SetIcon(Sprite icon)
	{
	}

	public virtual void SetLabelText(string text, bool isKey = true)
	{
	}

	public void SetSelection(bool set)
	{
	}

	public void SetIconActive(bool set)
	{
	}

	public void SetLabelActive(bool set)
	{
	}
}
