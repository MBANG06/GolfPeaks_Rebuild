using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class BlockMesh : CachedMonoBehaviour
{
	[SerializeField]
	private List<ABlockRenderer> m_Renderers;

	public void Initialize(ABlock block, Level level)
	{
	}

	public void Uninitialize()
	{
	}
}
