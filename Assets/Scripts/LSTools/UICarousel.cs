using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LSTools
{
	public class UICarousel : AUIBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		public readonly AEvent<float> OnDragPositionUpdated;

		public readonly AEvent OnDragFinished;

		[SerializeField]
		private Transform m_CarouselDir;

		[SerializeField]
		private AnimationCurve m_WrapCurve;

		[NonSerialized]
		protected List<AUICarouselElement> m_Elements;

		[NonSerialized]
		protected float m_ElementWidth;

		[NonSerialized]
		protected float m_DragStartPosition;

		[NonSerialized]
		protected float m_DragBuffer;

		protected const float DEFAULT_WIDTH = -1f;

		protected const float DRAG_ACCEL_THRESHOLD = 0.12f;

		protected const float SCREEN_WRAP_DISTANCE = 0.5f;

		public float Position { get; private set; }

		public float TargetPosition { get; private set; }

		public bool IsDirty { get; private set; }

		public bool IsDragging { get; private set; }

		public UICarousel()
		{
			OnDragPositionUpdated = new AEvent<float>();
			OnDragFinished = new AEvent();
			m_WrapCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
			m_Elements = new List<AUICarouselElement>();
			m_ElementWidth = DEFAULT_WIDTH;
		}

		public override void Initialize()
		{
			base.Initialize();
			ForcePosition(0f);
		}

		protected void LateUpdate()
		{
			CheckElementWidth();
			if (IsDirty)
			{
				RepositionElements();
			}
			UpdatePosition();
		}

		public void OnBeginDrag(PointerEventData data)
		{
			m_DragStartPosition = Position;
			IsDragging = true;
			m_DragBuffer = 0f;
		}

		public void OnDrag(PointerEventData data)
		{
			if (m_ElementWidth <= 0f)
			{
				return;
			}
			float drag = data.delta.x / m_ElementWidth;
			float pos = m_DragStartPosition + m_DragBuffer - drag;
			if (pos < 0f)
			{
				drag *= m_WrapCurve.Evaluate(-pos);
			}
			else if (pos > m_Elements.Count - 1)
			{
				drag *= m_WrapCurve.Evaluate(pos - (m_Elements.Count - 1));
			}
			m_DragBuffer -= drag;
			float newPosition = m_DragBuffer + m_DragStartPosition;
			SetPosition(newPosition);
			OnDragPositionUpdated?.Invoke(newPosition);
		}

		public void OnEndDrag(PointerEventData data)
		{
			if (m_ElementWidth <= 0f || Time.deltaTime <= 0f)
			{
				SetTargetPosition(Mathf.Round(Position));
				m_DragStartPosition = TargetPosition;
				m_DragBuffer = 0f;
				IsDragging = false;
				OnDragFinished?.Invoke();
				return;
			}
			float drag = data.delta.x / m_ElementWidth;
			float velocity = drag / Time.deltaTime;
			float target;
			if (Mathf.Abs(velocity) > DRAG_ACCEL_THRESHOLD && Mathf.Abs(velocity) != float.PositiveInfinity)
			{
				target = drag > 0f ? Mathf.Floor(Position) : Mathf.Ceil(Position);
			}
			else
			{
				target = Mathf.Round(Position);
			}
			SetTargetPosition(target);
			OnDragPositionUpdated?.Invoke(target);
			m_DragStartPosition = target;
			m_DragBuffer = 0f;
			IsDragging = false;
			OnDragFinished?.Invoke();
		}

		public void AddElement(AUICarouselElement element)
		{
			if (element == null)
			{
				return;
			}
			m_Elements.Add(element);
			Transform t = element.Transform;
			t.SetParent(m_CarouselDir);
			RectTransform rt = element.RectTransform;
			if (rt == null)
			{
				return;
			}
			rt.localPosition = Vector3.zero;
			rt.sizeDelta = Vector2.zero;
			rt.localScale = Vector3.one;
			if (m_ElementWidth == DEFAULT_WIDTH)
			{
				m_ElementWidth = rt.rect.width;
			}
			IsDirty = true;
		}

		public void RemoveElement(AUICarouselElement element)
		{
			if (m_Elements.Contains(element))
			{
				m_Elements.Remove(element);
				Transform t = element.Transform;
				if (t != null)
				{
					t.SetParent(null);
				}
				IsDirty = true;
			}
		}

		public void SetPosition(float pos)
		{
			if (Position == pos)
			{
				return;
			}
			float max = m_Elements.Count - 1 + SCREEN_WRAP_DISTANCE;
			float v = pos < max ? pos : max;
			if (v < -SCREEN_WRAP_DISTANCE)
			{
				v = -SCREEN_WRAP_DISTANCE;
			}
			Position = v;
			Vector3 cur = m_CarouselDir.localPosition;
			m_CarouselDir.localPosition = new Vector3(-v * m_ElementWidth, cur.y, cur.z);
		}

		public void ForcePosition(float pos)
		{
			if (IsDirty)
			{
				RepositionElements();
			}
			SetTargetPosition(pos);
			SetPosition(pos);
		}

		public void SetTargetPosition(float target)
		{
			if (m_Elements.Count == 0)
			{
				TargetPosition = 0f;
				return;
			}
			TargetPosition = Mathf.Clamp(target, 0f, m_Elements.Count - 1);
		}

		private void CheckElementWidth()
		{
			if (m_Elements.Count < 1)
			{
				return;
			}
			AUICarouselElement e = m_Elements[0];
			if (e == null)
			{
				return;
			}
			RectTransform rt = e.RectTransform;
			if (rt == null)
			{
				return;
			}
			float w = rt.rect.width;
			if (m_ElementWidth == w)
			{
				return;
			}
			m_ElementWidth = w;
			IsDirty = true;
			SetPosition(Position + -0.0001f);
		}

		private void RepositionElements()
		{
			for (int i = 0; i < m_Elements.Count; i++)
			{
				AUICarouselElement e = m_Elements[i];
				if (e == null)
				{
					continue;
				}
				Transform t = e.Transform;
				t.localPosition = new Vector3(m_ElementWidth * i, 0f, 0f);
			}
			IsDirty = false;
		}

		private void UpdatePosition()
		{
			if (IsDragging)
			{
				return;
			}
			SetPosition(Position + (TargetPosition - Position) * 0.4f);
		}
	}
}
