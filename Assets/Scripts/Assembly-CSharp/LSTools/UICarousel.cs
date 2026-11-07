using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Runtime.CompilerServices;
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

		public override void Initialize()
		{
			base.Initialize();
			ForcePosition(0f);
		}

		protected void LateUpdate()
		{
		}

		public void OnBeginDrag(PointerEventData data)
		{
			IsDragging = true;
			m_DragBuffer = 0f;
			m_DragStartPosition = Position;
		}

		public void OnDrag(PointerEventData data)
		{
		}

		public void OnEndDrag(PointerEventData data)
		{
		}

		public void AddElement(AUICarouselElement element)
		{
		}

		public void RemoveElement(AUICarouselElement element)
		{
			if (((List<object>)(object)m_Elements).Contains((object)element))
			{
				bool flag = ((List<object>)(object)m_Elements).Remove((object)element);
				Transform transform = element.Transform;
				transform.SetParent(null);
				IsDirty = true;
			}
		}

		public void SetPosition(float pos)
		{
		}

		public void ForcePosition(float pos)
		{
			if (~(IsDirty ? 1u : 0u) == 0)
			{
				RepositionElements();
			}
			SetTargetPosition(pos);
			SetPosition(pos);
		}

		public void SetTargetPosition(float target)
		{
		}

		private void CheckElementWidth()
		{
		}

		private void RepositionElements()
		{
		}

		private void UpdatePosition()
		{
		}
	}
}
