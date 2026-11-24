using LSTools;using UnityEngine;public class TintSpriteBlockRenderer : ASpriteBlockRenderer
{
	public override void Initialize(ABlock block)
	{
		m_Block = block;
		FindReferences();
		if (m_Renderer != null)
		{
			Color color = m_Renderer.color;
			m_Renderer.color = color * block.PaletteData.TopColorLow;
		}
	}
}
