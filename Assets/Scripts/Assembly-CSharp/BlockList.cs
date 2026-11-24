using System;
using System.Collections.Generic;
using UnityEngine;
using GolfEditor;
[CreateAssetMenu(fileName = "BlockList", menuName = "GolfPeaks/Block List", order = 100)]
public class BlockList : ScriptableObject
{
	public List<ABlock> Blocks;

	[NonSerialized]
	private string[] m_BlockNames;

	private bool m_AreNamesDirty;

	public ABlock this[int x]
	{
		get
		{
			return Blocks[x];
		}
	}

	public string[] GetBlockNames()
	{
		if (!m_AreNamesDirty && m_BlockNames != null)
		{
			return m_BlockNames;
		}
		m_BlockNames = new string[Blocks.Count];
		for (int i = 0; i < Blocks.Count; i++)
		{
			string text = string.Empty;
			ABlock aBlock = Blocks[i];
			if (aBlock != null)
			{
				text = aBlock.gameObject.name.Replace("Block", string.Empty);
			}
			m_BlockNames[i] = text;
		}
		m_AreNamesDirty = false;
		return m_BlockNames;
	}

	public void SetNamesDirty()
	{
		m_AreNamesDirty = true;
	}

	public BlockList()
	{
		Blocks = new List<ABlock>();
		m_AreNamesDirty = true;
	}
}