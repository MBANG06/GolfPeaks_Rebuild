using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonPaletteWidget : AUIBehaviour
{
	[SerializeField]
	private List<Image> m_BackImages;

	[SerializeField]
	private List<Image> m_FrontImages;

	[SerializeField]
	private List<Image> m_IconImages;

	public void SetPalette(WorldPaletteData data)
	{
	}

	private void SetListPalette(List<Image> images, Color col)
	{
	}
}
