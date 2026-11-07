using LSTools;
using UnityEngine;
using UnityEngine.UI;
using System;using System.Runtime.CompilerServices;
[RequireComponent(typeof(LayoutElement))]
public class UICardAnchor : CachedMonoBehaviour
{
	public readonly AEvent OnPositionChanged;

	[SerializeField]
	private LayoutElement m_LayoutElement;

	[SerializeField]
	private AnimationCurve m_MovementCurve;

	private Vector3 m_LastPos;

	private const float SELECTED_OFFSET = 60f;

	private const float DESELECTED_OFFSET = 0f;

	private const float DESPAWN_OFFSET = -120f;

	public AnimationCurve MovementCurve 	{
		get
		{
			return m_MovementCurve;
		}
	}

	public Vector3 Offset { get; private set; }
	private void Awake()
	{
		Transform transform = Transform;
		Vector3 localPosition = transform.localPosition;
		Vector3 lastPos = default;
		m_LastPos = lastPos;
		FindReferences();
	}

	private void Update()
	{
	}

	public void ResetSelection()
	{
	}

	public void SetSelection(bool set)
	{
	}

	public void SetDespawn()
	{
	}

	public Vector3 GetPosition()
	{
		return default;
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
	}
}
