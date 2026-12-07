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
		m_LastPos = Transform.localPosition;
		FindReferences();
	}

	private void Update()
	{
		Vector3 localPosition = Transform.localPosition;
		if ((m_LastPos - localPosition).sqrMagnitude >= 1E-10f)
		{
			OnPositionChanged.Invoke();
		}
		m_LastPos = Transform.localPosition;
	}

	public void ResetSelection()
	{
		Offset = new Vector3(0f, DESELECTED_OFFSET, 0f);
		OnPositionChanged.Invoke();
	}

	public void SetSelection(bool set)
	{
		Offset = new Vector3(0f, set ? SELECTED_OFFSET : DESELECTED_OFFSET, 0f);
		OnPositionChanged.Invoke();
	}

	public void SetDespawn()
	{
		Offset = new Vector3(0f, DESPAWN_OFFSET, 0f);
	}

	public Vector3 GetPosition()
	{
		return Transform.position + new Vector3(Offset.x * Transform.lossyScale.x, Offset.y * Transform.lossyScale.y, Offset.z * Transform.lossyScale.z);
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
		if (m_LayoutElement == null)
		{
			m_LayoutElement = GetComponent<LayoutElement>();
		}
	}

	public UICardAnchor()
	{
		OnPositionChanged = new AEvent();
		m_MovementCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
	}
}
