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

		public RectTransform RectTransform
		{
			get
			{
				if (m_RectTransform == null)
				{
					m_RectTransform = (RectTransform)transform;
				}
				return m_RectTransform;
			}
		}

		protected virtual bool m_InitializeVisible 		{
			get
			{
				return true;
			}
		}

		public bool IsVisible 		=> m_CurrentVisibility > 0f;

		protected virtual void Awake()
		{
			FindReferences();
		}

		protected virtual void Update()
		{
			if (m_UseFade)
			{
				UpdateVisibility();
			}
		}

		public virtual void Initialize()
		{
			if (m_UseFade && m_InitializeVisible)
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
			m_Group.blocksRaycasts = true;
			m_Group.interactable = true;
			HandleShow();
			m_TargetVisibility = 1f;
			if (!m_UseFade || force)
			{
				m_CurrentVisibility = 1f;
				m_PrevVisibility = 1f;
				HandleVisibilityUpdate(1f);
				if (sendEvent)
				{
					OnShown.Invoke(this);
				}
			}
		}

		protected virtual void HandleShow()
		{
		}

		public void Hide(bool force = false, bool sendEvent = true)
		{
			m_Group.blocksRaycasts = false;
			m_Group.interactable = false;
			HandleHide();
			m_TargetVisibility = 0f;
			if (!m_UseFade || force)
			{
				m_CurrentVisibility = 0f;
				m_PrevVisibility = 0f;
				HandleVisibilityUpdate(0f);
				if (sendEvent)
				{
					OnHidden.Invoke(this);
				}
			}
		}

		protected virtual void HandleHide()
		{
		}

		private void UpdateVisibility()
		{
			m_PrevVisibility = m_CurrentVisibility;
			if (m_CurrentVisibility == m_TargetVisibility)
			{
				return;
			}
			float num = m_TargetVisibility - m_CurrentVisibility;
			float num2 = ((num >= 0f) ? m_FadeInDuration : m_FadeOutDuration) + float.Epsilon;
			float num3 = Time.deltaTime / num2;
			if (num < 0f)
			{
				num3 = 0f - num3;
			}
			m_CurrentVisibility = Mathf.Clamp01(m_CurrentVisibility + num3);
			HandleVisibilityUpdate(m_CurrentVisibility);
			if (m_CurrentVisibility != m_TargetVisibility || m_PrevVisibility == m_CurrentVisibility)
			{
				return;
			}
			if (m_CurrentVisibility == 1f)
			{
				OnShown.Invoke(this);
			}
			else if (m_CurrentVisibility == 0f)
			{
				OnHidden.Invoke(this);
			}
		}

		protected void ForceVisibility(float value)
		{
			m_PrevVisibility = value;
			m_CurrentVisibility = value;
			m_TargetVisibility = value;
			HandleVisibilityUpdate(value);
		}

		protected virtual void HandleVisibilityUpdate(float progress)
		{
			m_Group.alpha = progress;
		}

		private void OnValidate()
		{
			FindReferences();
		}

		protected virtual void FindReferences()
		{
			if (m_Group == null)
			{
				m_Group = GetComponent<CanvasGroup>();
			}
		}

		protected AUIBehaviour()
		{
			OnShown = new AEvent<AUIBehaviour>();
			OnHidden = new AEvent<AUIBehaviour>();
			m_FadeInDuration = 1f;
			m_FadeOutDuration = 1f;
			m_TargetVisibility = 1f;
			m_Binder = new AEventBinder();
		}
	}
}
