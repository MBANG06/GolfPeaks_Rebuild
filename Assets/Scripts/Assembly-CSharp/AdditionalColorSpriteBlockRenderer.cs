using LSTools;using UnityEngine;public class AdditionalColorSpriteBlockRenderer : ASpriteBlockRenderer
{
	public override void Initialize(ABlock block)
	{
		m_Block = block;
		FindReferences();
		m_Renderer.color = m_Block.GetAdditionalColor();
	}
}
