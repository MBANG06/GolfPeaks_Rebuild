using System;
using UnityEngine;
using LSTools;
[RequireComponent(typeof(MeshRenderer))]
public abstract class AMeshBlockRenderer : ABlockRenderer
{
	[SerializeField]
	protected MeshRenderer m_Renderer;

	[NonSerialized]
	protected Material m_Material;

	public override void Initialize(ABlock block)
	{
		m_Block = block;
		FindReferences();
		if (m_Renderer != null && m_Material == null)
		{
			m_Material = new Material(m_Renderer.material);
			m_Renderer.material = m_Material;
		}
	}

	public override void Uninitialize()
	{
		base.Uninitialize();
		if (m_Material != null)
		{
			UnityEngine.Object.Destroy(m_Material);
			m_Material = null;
		}
	}

	private void OnDestroy()
	{
		if (m_Material != null)
		{
			UnityEngine.Object.Destroy(m_Material);
			m_Material = null;
		}
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
		if (m_Renderer == null)
		{
			m_Renderer = GetComponent<MeshRenderer>();
		}
	}
}
