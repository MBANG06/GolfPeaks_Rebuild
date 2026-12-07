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

	protected void FindReferences()
	{
		if (m_Renderer == null)
		{
			m_Renderer = GetComponent<SpriteRenderer>();
		}
	}
}
