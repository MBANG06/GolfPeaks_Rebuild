using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonPaletteWidget : AUIBehaviour
{
	[SerializeField]
	private List<Image> m_BackImages = new List<Image>();

	[SerializeField]
	private List<Image> m_FrontImages = new List<Image>();

	[SerializeField]
	private List<Image> m_IconImages = new List<Image>();

	public void SetPalette(WorldPaletteData data)
	{
		if (data != null)
		{
			SetListPalette(m_BackImages, data.ButtonBackColor);
			SetListPalette(m_FrontImages, data.ButtonFrontColor);
			SetListPalette(m_IconImages, data.ButtonIconColor);
		}
	}

	private void SetListPalette(List<Image> images, Color col)
	{
		for (int i = 0; i < images.Count; i++)
		{
			if (images[i] != null)
			{
				images[i].color = col;
			}
		}
	}
}
