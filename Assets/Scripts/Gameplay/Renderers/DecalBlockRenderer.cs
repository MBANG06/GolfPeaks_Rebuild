using System.Collections.Generic;
using UnityEngine;
using System;using LSTools;
public class DecalBlockRenderer : ABlockRenderer
{
	[SerializeField]
	private BillboardDecal m_DecalPrefab;

	[SerializeField]
	private int m_DecalCount = 4;

	private List<BillboardDecal> m_SpawnedDecals = new List<BillboardDecal>();

	private const float SIZE_MARGIN = 0.1f;

	private const int POSITION_SEARCH_THRESHOLD = 5;

	private const float MIN_DECAL_OFFSET = 0.2f;

	public override void Initialize(ABlock block)
	{
		m_Block = block;
		int num = UnityEngine.Random.Range(0, m_DecalCount);
		for (int i = 0; i < num; i++)
		{
			SpawnDecal();
		}
	}

	public override void Uninitialize()
	{
		ClearDecals();
	}

	private void SpawnDecal()
	{
		if (!(m_DecalPrefab != null))
		{
			return;
		}
		int num = 0;
		Vector3 position;
		bool flag;
		do
		{
			float x = UnityEngine.Random.Range(-(0.5f - SIZE_MARGIN), 0.5f - SIZE_MARGIN);
			float z = UnityEngine.Random.Range(-(0.5f - SIZE_MARGIN), 0.5f - SIZE_MARGIN);
			float y = m_Block.IsSloped ? (0f - Mathf.Clamp01((x + (0.5f - SIZE_MARGIN)) / (1f - SIZE_MARGIN * 2f)) * (0.5f - SIZE_MARGIN)) : 0f;
			position = new Vector3(x, y, z);
			flag = true;
			for (int i = 0; i < m_SpawnedDecals.Count; i++)
			{
				if (!flag)
				{
					continue;
				}
				BillboardDecal spawnedDecal = m_SpawnedDecals[i];
				if (spawnedDecal != null && Vector3.Distance(position, spawnedDecal.Transform.localPosition) < MIN_DECAL_OFFSET)
				{
					flag = false;
				}
			}
		}
		while (!flag && ++num < POSITION_SEARCH_THRESHOLD);
		if (flag)
		{
			BillboardDecal decal = UnityEngine.Object.Instantiate(m_DecalPrefab, base.Transform);
			decal.Transform.localPosition = position;
			decal.Initialize(m_Block);
			m_SpawnedDecals.Add(decal);
		}
	}

	private void ClearDecals()
	{
		for (int i = 0; i < m_SpawnedDecals.Count; i++)
		{
			BillboardDecal spawnedDecal = m_SpawnedDecals[i];
			if (spawnedDecal != null)
			{
				UnityEngine.Object.Destroy(spawnedDecal.gameObject);
			}
		}
		m_SpawnedDecals.Clear();
	}
}
