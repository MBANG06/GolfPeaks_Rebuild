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
	}
}
