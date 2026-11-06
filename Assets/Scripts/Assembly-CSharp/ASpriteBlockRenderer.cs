using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class ASpriteBlockRenderer : ABlockRenderer
{
	[SerializeField]
	protected SpriteRenderer m_Renderer;

	public override void Initialize(ABlock block)
	{
	}

	private void OnValidate()
	{
	}

	private void FindReferences()
	{
	}
}
