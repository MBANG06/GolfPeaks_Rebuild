using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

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

		public Button Button => null;

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		protected virtual void HandleButtonClicked()
		{
		}

		public void SetInteractable(bool set)
		{
		}

		public bool IsInteractable()
		{
			return false;
		}

		protected override void FindReferences()
		{
		}

		public virtual void OnPointerEnter(PointerEventData eventData)
		{
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
		}

		public virtual void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnSelect(BaseEventData eventData)
		{
		}

		public void ActivateButton()
		{
		}

		public void DeactivateButton()
		{
		}
	}
}
