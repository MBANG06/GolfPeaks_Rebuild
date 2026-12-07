using LSTools;using UnityEngine;public class AdditionalColorSpriteBlockRenderer : ASpriteBlockRenderer
{
	public override void Initialize(ABlock block)
	{
		m_Block = block;
		FindReferences();
		if (m_Renderer != null && m_Block != null)
		{
			m_Renderer.color = m_Block.GetAdditionalColor();
		}
	}
}
