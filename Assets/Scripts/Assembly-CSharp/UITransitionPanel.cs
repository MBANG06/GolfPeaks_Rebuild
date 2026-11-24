using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UITransitionPanel : AUIPanel
{
	[CompilerGenerated]
	private sealed class _003CCoroutine_Transition_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UITransitionPanel _003C_003E4__this;

		public Vector3 origin;

		public Color col;

		public bool show;

		private RectTransform _003Crt_003E5__2;

		private float _003Ctimer_003E5__3;

		private float _003Cfrom_003E5__4;

		private float _003Cto_003E5__5;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CCoroutine_Transition_003Ed__14(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			UITransitionPanel uITransitionPanel = _003C_003E4__this;
			switch (_003C_003E1__state)
			{
			case 0:
				_003C_003E1__state = -1;
				if (_003C_003E4__this == null)
				{
					return false;
				}
				_003C_003E4__this.IsTransitioning = true;
				if (uITransitionPanel.m_TransitionImage == null)
				{
					return false;
				}
				_003Crt_003E5__2 = uITransitionPanel.m_TransitionImage.rectTransform;
				_003Crt_003E5__2.position = origin;
				uITransitionPanel.m_TransitionImage.color = col;
				_003Ctimer_003E5__3 = 0f;
				_003Cfrom_003E5__4 = (show ? 0f : TARGET_SCALE);
				_003Cto_003E5__5 = (show ? TARGET_SCALE : 0f);
				break;
			case 1:
				_003C_003E1__state = -1;
				if (!(_003Ctimer_003E5__3 < TRANSITION_DURATION))
				{
					if (_003Crt_003E5__2 == null)
					{
						return false;
					}
					_003Crt_003E5__2.sizeDelta = new Vector2(_003Cto_003E5__5, _003Cto_003E5__5);
					uITransitionPanel.IsTransitioning = false;
					if (_003C_003E4__this.OnFinished == null)
					{
						return false;
					}
					_003C_003E4__this.OnFinished.Invoke();
					if (uITransitionPanel.m_RaycastLock == null)
					{
						return false;
					}
					uITransitionPanel.m_RaycastLock.SetActive(value: false);
					return false;
				}
				if (_003Ctimer_003E5__3 > HIDE_RAYCAST_DISABLE_PROGRESS && !show)
				{
					if (uITransitionPanel.m_RaycastLock == null)
					{
						return false;
					}
					if (uITransitionPanel.m_RaycastLock.activeSelf)
					{
						uITransitionPanel.m_RaycastLock.SetActive(value: false);
					}
				}
				break;
			default:
				return false;
			}
			float num = (show ? EasingHelper.EaseInCirc(_003Cfrom_003E5__4, _003Cto_003E5__5, _003Ctimer_003E5__3) : EasingHelper.EaseOutQuad(_003Cfrom_003E5__4, _003Cto_003E5__5, _003Ctimer_003E5__3));
			_003Crt_003E5__2.sizeDelta = new Vector2(num, num);
			_003Ctimer_003E5__3 += Time.deltaTime;
			_003C_003E2__current = null;
			_003C_003E1__state = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public readonly AEvent OnFinished = new AEvent();

	[SerializeField]
	private Image m_TransitionImage;

	[SerializeField]
	private GameObject m_RaycastLock;

	private const float TRANSITION_DURATION = 1f;

	private const float TARGET_SCALE = 5000f;

	private const float HIDE_RAYCAST_DISABLE_PROGRESS = 0.5f;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public bool IsTransitioning { get; private set; }

	public override void Initialize()
	{
		base.Initialize();
		m_TransitionImage.rectTransform.sizeDelta = Vector2.zero;
		m_RaycastLock.SetActive(value: false);
	}

	public void StartTransition(Vector3 origin, Color col, bool show)
	{
		m_RaycastLock.SetActive(value: true);
		StartCoroutine(Coroutine_Transition(origin, col, show));
	}

	[IteratorStateMachine(typeof(_003CCoroutine_Transition_003Ed__14))]
	public IEnumerator Coroutine_Transition(Vector3 origin, Color col, bool show)
	{
		IsTransitioning = true;
		RectTransform rt = m_TransitionImage.rectTransform;
		rt.position = origin;
		m_TransitionImage.color = col;
		float timer = 0f;
		float from = (show ? 0f : TARGET_SCALE);
		float to = (show ? TARGET_SCALE : 0f);
		while (timer < TRANSITION_DURATION)
		{
			if (!show && timer > HIDE_RAYCAST_DISABLE_PROGRESS && m_RaycastLock.activeSelf)
			{
				m_RaycastLock.SetActive(value: false);
			}
			float num = (show ? EasingHelper.EaseInCirc(from, to, timer) : EasingHelper.EaseOutQuad(from, to, timer));
			rt.sizeDelta = new Vector2(num, num);
			timer += Time.deltaTime;
			yield return null;
		}
		rt.sizeDelta = new Vector2(to, to);
		IsTransitioning = false;
		OnFinished.Invoke();
		m_RaycastLock.SetActive(value: false);
	}

	public void SetColor(Color col)
	{
		m_TransitionImage.color = col;
	}
}
