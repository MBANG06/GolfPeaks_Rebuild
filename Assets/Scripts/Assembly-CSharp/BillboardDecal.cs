using System.Collections.Generic;
using LSTools;
using UnityEngine;

[RequireComponent(typeof(Billboard), typeof(SpriteRenderer))]
public class BillboardDecal : CachedMonoBehaviour
{
	[SerializeField]
	private Billboard m_Billboard;

	[SerializeField]
	private SpriteRenderer m_Renderer;

	[SerializeField]
	private List<Sprite> m_Sprites;

	private void Awake()
	{
		FindReferences();
	}

	public void Initialize(ABlock block)
	{
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
	}
}
