using System.Collections.Generic;
using UnityEngine;
using LSTools;
public class RandomSpriteBlockRenderer : ASpriteBlockRenderer
{
	[SerializeField]
	private List<Sprite> m_SpriteList;

	[SerializeField]
	private bool m_UseDirectionOverride;

	[SerializeField]
	private List<Sprite> m_SouthSpriteList;

	[SerializeField]
	private bool m_RandomXFlip= true;

	[SerializeField]
	private bool m_RandomYFlip;

	public override void Initialize(ABlock block)
	{
		m_Block = block;
		FindReferences();
		if (m_Renderer == null || block == null)
		{
			return;
		}
		List<Sprite> list = (((int)block.Data.Direction & ~1) == (int)EDirection.SE && m_UseDirectionOverride) ? m_SouthSpriteList : m_SpriteList;
		if (list == null || list.Count < 1)
		{
			return;
		}
		m_Renderer.sprite = list[Random.Range(0, list.Count)];
		if (m_RandomXFlip)
		{
			m_Renderer.flipX = Random.Range(0f, 1f) > 0.5f;
		}
		if (m_RandomYFlip)
		{
			m_Renderer.flipY = Random.Range(0f, 1f) > 0.5f;
		}
	}
}
