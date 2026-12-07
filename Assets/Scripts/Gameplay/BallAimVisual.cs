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

	private Color m_BaseStartColor = Color.white;

	private Color m_BaseEndColor = Color.white;

	private bool m_HintMode;

	private EDirection m_CurrentDirection;

	private const float SCROLLING_SPEED = -1f;

	private static readonly Color HINT_COLOR = new Color(1f, 0.85f, 0.2f, 1f);

	public bool IsVisible { get; private set; }

	protected virtual void Awake()
	{
		FindReferences();
		if (m_Renderer != null)
		{
			m_Material = new Material(m_Renderer.material);
			m_Renderer.material = m_Material;
			m_BaseStartColor = m_Renderer.startColor;
			m_BaseEndColor = m_Renderer.endColor;
		}
		SetVisible(false);
	}

	private void OnDestroy()
	{
		if (m_Material != null)
		{
			Destroy(m_Material);
			m_Material = null;
		}
	}

	public void Update()
	{
		if (IsVisible)
		{
			UpdateScrolling();
			if (m_HintMode && m_Renderer != null)
			{
				float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 6f);
				float t = 0.55f + 0.45f * pulse;
				m_Renderer.startColor = Color.Lerp(m_BaseStartColor, HINT_COLOR, t);
				m_Renderer.endColor = Color.Lerp(m_BaseEndColor, HINT_COLOR, t);
			}
		}
	}

	public void SetHintMode(bool active)
	{
		m_HintMode = active;
		if (!active && m_Renderer != null)
		{
			m_Renderer.startColor = m_BaseStartColor;
			m_Renderer.endColor = m_BaseEndColor;
		}
	}

	public void SetVisible(bool set)
	{
		if (set && !IsVisible && GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
		if (m_Renderer != null)
		{
			m_Renderer.enabled = set;
		}
		IsVisible = set;
	}

	public void SetDirection(EDirection dir)
	{
		if (IsVisible && m_CurrentDirection != dir && GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
		m_CurrentDirection = dir;
		Transform.localRotation = Quaternion.Euler(0f, (float)dir * 90f, 0f);
	}

	private void UpdateScrolling()
	{
		if (m_Material == null)
		{
			return;
		}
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
