using UnityEngine;
using UnityEngine.UI;
using LSTools;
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
		if (m_Icon != null)
		{
			GameObject gameObject = m_Icon.gameObject;
			gameObject.SetActive(value: true);
			m_Icon.sprite = icon;
		}
	}

	public virtual void SetLabelText(string text, bool isKey = true)
	{
		if (m_Label != null)
		{
			GameObject gameObject = m_Label.gameObject;
			gameObject.SetActive(value: true);
			m_Label.SetText(text, isKey);
		}
	}

	public void SetSelection(bool set)
	{
		if (m_SelectionBG != null)
		{
			GameObject gameObject = m_SelectionBG.gameObject;
			gameObject.SetActive(set);
		}
	}

	public void SetIconActive(bool set)
	{
		if (m_Icon != null)
		{
			GameObject gameObject = m_Icon.gameObject;
			gameObject.SetActive(set);
		}
	}

	public void SetLabelActive(bool set)
	{
		if (m_Label != null)
		{
			GameObject gameObject = m_Label.gameObject;
			gameObject.SetActive(set);
		}
	}
}
