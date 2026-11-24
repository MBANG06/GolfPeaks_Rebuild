using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Rewired.ComponentControls
{
	public class TouchPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
	{
		[SerializeField]
		private bool _interactable = true;

		[SerializeField]
		private bool _visible = false;

		[SerializeField]
		private Graphic _targetGraphic;

		private bool m_IsPressed;

		public event Action PressDownEvent;

		public event Action PressUpEvent;

		public event Action<Vector2> ValueChangedEvent;

		public Vector2 touchStartPosition { get; private set; }

		public Vector2 touchPosition { get; private set; }

		private void Awake()
		{
			ApplyVisibility();
		}

		private void OnEnable()
		{
			ApplyVisibility();
		}

		private void ApplyVisibility()
		{
			if (_targetGraphic == null)
			{
				_targetGraphic = GetComponent<Graphic>();
			}
			if (!_visible && _targetGraphic != null)
			{
				_targetGraphic.color = new Color(_targetGraphic.color.r, _targetGraphic.color.g, _targetGraphic.color.b, 0f);
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (!_interactable)
			{
				return;
			}
			m_IsPressed = true;
			touchStartPosition = eventData.position;
			touchPosition = eventData.position;
			PressDownEvent?.Invoke();
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (!_interactable || !m_IsPressed)
			{
				return;
			}
			touchPosition = eventData.position;
			ValueChangedEvent?.Invoke(touchPosition - touchStartPosition);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (!_interactable || !m_IsPressed)
			{
				return;
			}
			m_IsPressed = false;
			touchPosition = eventData.position;
			PressUpEvent?.Invoke();
		}
	}
}
