using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BlockList", menuName = "GolfPeaks/Block List", order = 100)]
public class BlockList : ScriptableObject
{
	public List<ABlock> Blocks;

	[NonSerialized]
	private string[] m_BlockNames;

	private bool m_AreNamesDirty;

	public ABlock this[int x] => null;

	public string[] GetBlockNames()
	{
		return null;
	}

	public void SetNamesDirty()
	{
	}
}
