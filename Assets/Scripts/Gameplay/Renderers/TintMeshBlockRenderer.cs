using LSTools;using UnityEngine;public class TintMeshBlockRenderer : AMeshBlockRenderer
{
	private const string TOP_LOW_COLOR_KEYWORD = "_TopColorLow";

	private const string TOP_HIGH_COLOR_KEYWORD = "_TopColorHigh";

	private const string SIDE_COLOR_KEYWORD = "_SideColor";

	private const string FOG_COLOR_KEYWORD = "_FogColor";

	public override void Initialize(ABlock block)
	{
		base.Initialize(block);
		if (m_Material != null && block != null)
		{
			if (block.PaletteData != null)
			{
				m_Material.SetColor(TOP_LOW_COLOR_KEYWORD, block.PaletteData.TopColorLow);
				m_Material.SetColor(TOP_HIGH_COLOR_KEYWORD, block.PaletteData.TopColorHigh);
				m_Material.SetColor(SIDE_COLOR_KEYWORD, block.PaletteData.SideColor);
			}
			if (block.Level != null && block.Level.Data != null)
			{
				WorldPaletteData palette = block.Level.Data.GetPalette();
				if (palette != null)
				{
					m_Material.SetColor(FOG_COLOR_KEYWORD, palette.BackgroundColor);
				}
			}
		}
	}
}
