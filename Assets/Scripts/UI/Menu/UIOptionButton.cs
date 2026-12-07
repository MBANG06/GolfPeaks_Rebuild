using UnityEngine;
using System;using LSTools;
public class UIOptionButton : UIMainMenuButton
{
	[SerializeField]
	private LocalizedTMP_Text m_OptionLabel;

	public void SetOptionLabelKey(string key)
	{
		if (m_OptionLabel != null)
		{
			m_OptionLabel.SetKey(key);
		}
	}
}
