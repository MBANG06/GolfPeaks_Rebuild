using System.Collections.Generic;
using UnityEngine;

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
	}

	public override void Uninitialize()
	{
	}

	private void SpawnDecal()
	{
	}

	private void ClearDecals()
	{
	}
}
