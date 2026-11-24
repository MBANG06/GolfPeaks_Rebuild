using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
using UnityEngine.Events;
namespace LSTools
{
	[RequireComponent(typeof(Button))]
	public class UIButton : AUIBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler
	{
		public readonly AEvent OnClicked;

		public readonly AEvent<UIButton> OnEnter;

		public readonly AEvent OnDown;

		public readonly AEvent OnUp;

		public readonly AEvent<UIButton> OnExit;

		public readonly AEvent<UIButton> OnSelected;

		[SerializeField]
		protected Button m_Button;

		public bool IsHeld { get; private set; }

		public Button Button 		{
			get
			{
				return m_Button;
			}
		}

		protected override void Awake()
		{
			FindReferences();
			m_Button.onClick.AddListener(HandleButtonClicked);
		}

		private void OnDestroy()
		{
			m_Button.onClick.RemoveListener(HandleButtonClicked);
		}

		protected virtual void HandleButtonClicked()
		{
			OnClicked.Invoke();
		}

		public void SetInteractable(bool set)
		{
			m_Button.interactable = set;
		}

		public bool IsInteractable()
		{
			return m_Button.interactable;
		}

		protected override void FindReferences()
		{
			base.FindReferences();
			if (m_Button == null)
			{
				m_Button = GetComponent<Button>();
			}
		}

		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			OnEnter.Invoke(this);
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
			IsHeld = true;
			OnDown.Invoke();
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
			IsHeld = false;
			OnUp.Invoke();
		}

		public virtual void OnPointerExit(PointerEventData eventData)
		{
			OnExit.Invoke(this);
		}

		public void OnSelect(BaseEventData eventData)
		{
			OnSelected.Invoke(this);
		}

		public void ActivateButton()
		{
			m_Button.interactable = true;
		}

		public void DeactivateButton()
		{
			m_Button.interactable = false;
		}

		public UIButton()
		{
			OnClicked = new AEvent();
			OnEnter = new AEvent<UIButton>();
			OnDown = new AEvent();
			OnUp = new AEvent();
			OnExit = new AEvent<UIButton>();
			OnSelected = new AEvent<UIButton>();
		}
	}
}
