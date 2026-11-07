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
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
	}
}
