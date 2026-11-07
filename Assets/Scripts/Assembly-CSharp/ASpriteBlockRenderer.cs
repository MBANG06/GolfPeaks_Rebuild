using UnityEngine;
using LSTools;
[RequireComponent(typeof(SpriteRenderer))]
public abstract class ASpriteBlockRenderer : ABlockRenderer
{
	[SerializeField]
	protected SpriteRenderer m_Renderer;

	public override void Initialize(ABlock block)
	{
		m_Block = block;
		FindReferences();
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
	}
}
