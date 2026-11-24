using System.Collections.Generic;
using LSTools;
using UnityEngine;
using System;
public class BlockMesh : CachedMonoBehaviour
{
	[SerializeField]
	private List<ABlockRenderer> m_Renderers;

	public void Initialize(ABlock block, Level level)
	{
		for (int i = 0; i < m_Renderers.Count; i++)
		{
			ABlockRenderer aBlockRenderer = m_Renderers[i];
			if (aBlockRenderer != null)
			{
				aBlockRenderer.Initialize(block);
			}
		}
	}

	public void Uninitialize()
	{
		for (int i = 0; i < m_Renderers.Count; i++)
		{
			ABlockRenderer aBlockRenderer = m_Renderers[i];
			if (aBlockRenderer != null)
			{
				aBlockRenderer.Uninitialize();
			}
		}
	}
}
