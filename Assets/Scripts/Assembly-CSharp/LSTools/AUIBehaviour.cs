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

		protected virtual bool m_InitializeVisible 		{
			get
			{
				return true;
			}
		}

		public bool IsVisible 		=> false;
		protected virtual void Awake()
		{
		}

		protected virtual void Update()
		{
			if (~(m_UseFade ? 1u : 0u) == 0)
			{
				UpdateVisibility();
			}
		}

		public virtual void Initialize()
		{
			if (~(m_UseFade ? 1u : 0u) == 0 && m_InitializeVisible)
			{
				Hide(force: true, sendEvent: false);
			}
			bool initializeVisible = m_InitializeVisible;
			SetVisibility(initializeVisible);
		}

		public virtual void Uninitialize()
		{
			Hide();
		}

		public void SetVisibility(bool set, bool force = false)
		{
			if (set)
			{
				Show(force);
			}
			else
			{
				Hide(force);
			}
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
			m_Group.alpha = progress;
		}

		private void OnValidate()
		{
		}

		protected virtual void FindReferences()
		{
		}
	}
}
