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
		m_Material = new Material(m_Renderer.material);
		m_Renderer.material = m_Material;
		SetVisible(false);
		FindReferences();
	}

	public void Update()
	{
		if (IsVisible)
		{
			UpdateScrolling();
		}
	}

	public void SetVisible(bool set)
	{
		if (set && !IsVisible)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
		m_Renderer.enabled = set;
		IsVisible = set;
	}

	public void SetDirection(EDirection dir)
	{
		if (IsVisible && m_CurrentDirection != dir)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
		m_CurrentDirection = dir;
		Transform.localRotation = Quaternion.Euler(0f, (float)dir * 90f, 0f);
	}

	private void UpdateScrolling()
	{
		Vector2 mainTextureOffset = m_Material.mainTextureOffset;
		mainTextureOffset.x += SCROLLING_SPEED * Time.deltaTime;
		m_Material.mainTextureOffset = mainTextureOffset;
	}

	private void OnValidate()
	{
		FindReferences();
	}

	protected virtual void FindReferences()
	{
		if (m_Renderer == null)
		{
			m_Renderer = GetComponent<LineRenderer>();
		}
	}
}
