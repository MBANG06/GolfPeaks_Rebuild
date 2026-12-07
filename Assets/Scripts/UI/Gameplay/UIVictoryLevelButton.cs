using UnityEngine;

public class UIVictoryLevelButton : UILevelButton
{
	[SerializeField]
	private UIButtonPaletteWidget m_PaletteWidget;

	public void SetPalette(WorldPaletteData data)
	{
		if (m_PaletteWidget != null)
		{
			m_PaletteWidget.SetPalette(data);
		}
	}
}
