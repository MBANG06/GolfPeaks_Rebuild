using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CHandleFadeOut_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MusicPlayer _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		private float _003CstartVolume_003E5__3;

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
		public _003CHandleFadeOut_003Ed__12(int _003C_003E1__state)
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
	private AudioSource m_AudioSource;

	[SerializeField]
	private bool m_PlayOnInitialize;

	[SerializeField]
	private float m_FadeOutDuration;

	[NonSerialized]
	private AudioManager m_AudioManager;

	private Coroutine m_ActiveCoroutine;

	private readonly AEventBinder m_Binder;

	protected virtual void Awake()
	{
	}

	private void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public void Initialize(AudioManager am)
	{
		m_AudioManager = am;
		Play();
	}

	public void Play()
	{
		if (m_AudioManager != null)
		{
			m_AudioManager.PlaySource(m_AudioSource);
		}
	}

	public void PlayClip(AudioClip clip)
	{
		if (m_AudioSource.isPlaying)
		{
			if (!m_AudioSource.isPlaying)
			{
				return;
			}
			AudioClip clip2 = m_AudioSource.clip;
			if (!(clip != clip2))
			{
				return;
			}
		}
		m_AudioSource.Stop();
		m_AudioSource.clip = clip;
		m_AudioSource.volume = 1f;
		if (clip != null)
		{
			Play();
		}
	}

	public void FadeOut()
	{
		if (m_ActiveCoroutine != null)
		{
			StopCoroutine(m_ActiveCoroutine);
		}
		IEnumerator routine = HandleFadeOut();
		Coroutine activeCoroutine = StartCoroutine(routine);
		m_ActiveCoroutine = activeCoroutine;
	}

	[IteratorStateMachine(typeof(_003CHandleFadeOut_003Ed__12))]
	private IEnumerator HandleFadeOut()
	{
		return null;
	}

	private void OnValidate()
	{
	}

	protected virtual void FindReferences()
	{
	}
}
