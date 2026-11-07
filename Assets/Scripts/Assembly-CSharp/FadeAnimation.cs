using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class FadeAnimation : AUIBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStartFadeOutCoroutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public FadeAnimation _003C_003E4__this;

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
		public _003CStartFadeOutCoroutine_003Ed__14(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	private Image m_Image;

	[SerializeField]
	private Color m_DefaultFullColor;

	[SerializeField]
	private Color m_DefaultFadedColor;

	private Color m_FadedColor;

	private Color m_FullColor;

	[SerializeField]
	private AnimationCurve m_FadeOutCurve;

	[SerializeField]
	private AnimationCurve m_FadeInCurve;

	private Coroutine m_WaitingCoroutine;

	private const float ANIM_DURATION = 1f;

	private float m_Timer;

	private bool m_IsFadingOut;

	private bool m_IsFadingIn;

	[SerializeField]
	private bool m_FadedIn;

	public void StartFadeOutAnimation(float delay)
	{
		IEnumerator routine = StartFadeOutCoroutine(delay);
		Coroutine waitingCoroutine = StartCoroutine(routine);
		m_WaitingCoroutine = waitingCoroutine;
	}

	[IteratorStateMachine(typeof(_003CStartFadeOutCoroutine_003Ed__14))]
	private IEnumerator StartFadeOutCoroutine(float delay)
	{
		return null;
	}

	private void StartFadeOut()
	{
	}

	public void StartFadeInAnimation()
	{
	}

	private void FixedUpdate()
	{
	}
}
