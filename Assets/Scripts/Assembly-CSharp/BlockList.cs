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

	public ABlock this[int x] 	{
		get
		{
			if (Blocks != null)
			{
				return (ABlock)((List<object>)(object)Blocks)[x];
			}
			return (ABlock)(object)new NullReferenceException();
		}
	}

	public string[] GetBlockNames()
	{
		return null;
	}

	public void SetNamesDirty()
	{
		m_AreNamesDirty = true;
	}
}
