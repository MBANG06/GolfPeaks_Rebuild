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
		if (m_Sprites.Count >= 1)
		{
			m_Renderer.sprite = m_Sprites[Random.Range(0, m_Sprites.Count)];
		}
		m_Renderer.color = block.PaletteData.TopColorLow;
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
		if (m_Billboard == null)
		{
			m_Billboard = GetComponent<Billboard>();
		}
		if (m_Renderer == null)
		{
			m_Renderer = GetComponent<SpriteRenderer>();
		}
	}
}
