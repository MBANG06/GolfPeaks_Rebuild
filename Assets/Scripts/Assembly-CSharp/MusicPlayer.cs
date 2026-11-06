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
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CHandleFadeOut_003Ed__12(int _003C_003E1__state)
		{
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
	}

	public void Initialize(AudioManager am)
	{
	}

	public void Play()
	{
	}

	public void PlayClip(AudioClip clip)
	{
	}

	public void FadeOut()
	{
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
