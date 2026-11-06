using System;
using LSTools;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BallAimVisual : CachedMonoBehaviour
{
	[SerializeField]
	private LineRenderer m_Renderer;

	[NonSerialized]
	private Material m_Material;

	private EDirection m_CurrentDirection;

	private const float SCROLLING_SPEED = -1f;

	public bool IsVisible { get; private set; }

	protected virtual void Awake()
	{
	}

	public void Update()
	{
	}

	public void SetVisible(bool set)
	{
	}

	public void SetDirection(EDirection dir)
	{
	}

	private void UpdateScrolling()
	{
	}

	private void OnValidate()
	{
	}

	protected virtual void FindReferences()
	{
	}
}
