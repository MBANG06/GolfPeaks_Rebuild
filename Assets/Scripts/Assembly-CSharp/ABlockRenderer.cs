using System;
using LSTools;

public abstract class ABlockRenderer : CachedMonoBehaviour
{
	[NonSerialized]
	protected ABlock m_Block;

	public virtual void Initialize(ABlock block)
	{
	}

	public virtual void Uninitialize()
	{
	}
}
