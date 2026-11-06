using System;
using UnityEngine;

namespace LSTools
{
	[RequireComponent(typeof(CanvasGroup))]
	public abstract class AUIBehaviour : CachedMonoBehaviour
	{
		public readonly AEvent<AUIBehaviour> OnShown;

		public readonly AEvent<AUIBehaviour> OnHidden;

		[SerializeField]
		protected CanvasGroup m_Group;

		[Space]
		[SerializeField]
		protected bool m_UseFade;

		[SerializeField]
		[Range(0f, 5f)]
		protected float m_FadeInDuration;

		[SerializeField]
		[Range(0f, 5f)]
		protected float m_FadeOutDuration;

		protected float m_TargetVisibility;

		protected float m_PrevVisibility;

		protected float m_CurrentVisibility;

		[NonSerialized]
		private RectTransform m_RectTransform;

		protected readonly AEventBinder m_Binder;

		public RectTransform RectTransform => null;

		protected virtual bool m_InitializeVisible => false;

		public bool IsVisible => false;

		protected virtual void Awake()
		{
		}

		protected virtual void Update()
		{
		}

		public virtual void Initialize()
		{
		}

		public virtual void Uninitialize()
		{
		}

		public void SetVisibility(bool set, bool force = false)
		{
		}

		public void Show(bool force = false, bool sendEvent = true)
		{
		}

		protected virtual void HandleShow()
		{
		}

		public void Hide(bool force = false, bool sendEvent = true)
		{
		}

		protected virtual void HandleHide()
		{
		}

		private void UpdateVisibility()
		{
		}

		protected void ForceVisibility(float value)
		{
		}

		protected virtual void HandleVisibilityUpdate(float progress)
		{
		}

		private void OnValidate()
		{
		}

		protected virtual void FindReferences()
		{
		}
	}
}
