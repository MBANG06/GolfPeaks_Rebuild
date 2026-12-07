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
			switch (_003C_003E1__state)
			{
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(delay);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E4__this.StartFadeOut();
				return false;
			default:
				return false;
			}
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
		m_WaitingCoroutine = StartCoroutine(StartFadeOutCoroutine(delay));
	}

	[IteratorStateMachine(typeof(_003CStartFadeOutCoroutine_003Ed__14))]
	private IEnumerator StartFadeOutCoroutine(float delay)
	{
		return new _003CStartFadeOutCoroutine_003Ed__14(0)
		{
			_003C_003E4__this = this,
			delay = delay
		};
	}

	private void StartFadeOut()
	{
		if (!m_FadedIn)
		{
			return;
		}
		m_FadedIn = false;
		m_FadedColor = m_DefaultFadedColor;
		m_FullColor = m_DefaultFullColor;
		if ((bool)GolfManager.Instance.Game && GolfManager.Instance.Game.LevelMgr != null)
		{
			LevelData data = GolfManager.Instance.Game.LevelMgr.CurrentLevel.Data;
			WorldPaletteData palette = data.GetPalette();
			if (data != null && palette != null)
			{
				m_FullColor = palette.BackgroundColor;
				m_FadedColor = new Color(m_FullColor.r, m_FullColor.g, m_FullColor.b, 0f);
			}
		}
		m_Image.color = m_FadedColor;
		m_IsFadingOut = true;
		m_IsFadingIn = false;
		m_Timer = 0f;
		m_Image.gameObject.SetActive(true);
	}

	public void StartFadeInAnimation()
	{
		if (m_FadedIn)
		{
			return;
		}
		if (m_WaitingCoroutine != null)
		{
			StopCoroutine(m_WaitingCoroutine);
		}
		m_FadedIn = true;
		m_FadedColor = m_DefaultFadedColor;
		m_FullColor = m_DefaultFullColor;
		if ((bool)GolfManager.Instance.Game && GolfManager.Instance.Game.LevelMgr != null)
		{
			LevelData data = GolfManager.Instance.Game.LevelMgr.CurrentLevel.Data;
			WorldPaletteData palette = data.GetPalette();
			if (data != null && palette != null)
			{
				m_FullColor = palette.BackgroundColor;
				m_FadedColor = new Color(m_FullColor.r, m_FullColor.g, m_FullColor.b, 0f);
			}
		}
		m_Image.color = m_FullColor;
		m_IsFadingOut = false;
		m_IsFadingIn = true;
		m_Timer = 0f;
		if (!m_Image.gameObject.activeSelf)
		{
			m_Image.gameObject.SetActive(true);
		}
	}

	private void FixedUpdate()
	{
		if (m_IsFadingIn && !m_IsFadingOut)
		{
			if (m_Timer >= ANIM_DURATION)
			{
				m_IsFadingIn = false;
				m_Image.color = m_FadedColor;
				m_Image.gameObject.SetActive(false);
			}
			m_Timer += Time.deltaTime;
			m_Image.color = Color.Lerp(m_FullColor, m_FadedColor, Mathf.Clamp01(m_FadeInCurve.Evaluate(m_Timer)));
		}
		if (m_IsFadingOut)
		{
			if (m_Timer >= ANIM_DURATION)
			{
				m_IsFadingOut = false;
				m_Image.color = m_FullColor;
			}
			m_Timer += Time.deltaTime;
			m_Image.color = Color.Lerp(m_FadedColor, m_FullColor, Mathf.Clamp01(m_FadeOutCurve.Evaluate(m_Timer)));
		}
	}
}
