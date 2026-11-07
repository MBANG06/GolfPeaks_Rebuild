using System.Collections.Generic;
using UnityEngine;
using System;using LSTools;
public class DecalBlockRenderer : ABlockRenderer
{
	[SerializeField]
	private BillboardDecal m_DecalPrefab;

	[SerializeField]
	private int m_DecalCount;

	private List<BillboardDecal> m_SpawnedDecals;

	private const float SIZE_MARGIN = 0.1f;

	private const int POSITION_SEARCH_THRESHOLD = 5;

	private const float MIN_DECAL_OFFSET = 0.2f;

	public override void Initialize(ABlock block)
	{
		m_Block = block;
		int num = UnityEngine.Random.Range(0, m_DecalCount);
		if (num >= 1)
		{
			int num2 = num;
			do
			{
				SpawnDecal();
				num2--;
			}
			while (num2 != 1);
		}
	}

	public override void Uninitialize()
	{
		ClearDecals();
	}

	private void SpawnDecal()
	{
	}

	private void ClearDecals()
	{
	}
}
