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
			MusicPlayer musicPlayer = _003C_003E4__this;
			switch (_003C_003E1__state)
			{
			case 0:
				_003C_003E1__state = -1;
				_003Ctimer_003E5__2 = 0f;
				_003CstartVolume_003E5__3 = musicPlayer.m_AudioSource.volume;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			default:
				return false;
			}
			if (_003Ctimer_003E5__2 < musicPlayer.m_FadeOutDuration)
			{
				musicPlayer.m_AudioSource.volume = Mathf.Lerp(_003CstartVolume_003E5__3, 0f, _003Ctimer_003E5__2 / musicPlayer.m_FadeOutDuration);
				_003Ctimer_003E5__2 += Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			musicPlayer.m_AudioSource.volume = 0f;
			musicPlayer.m_AudioSource.Stop();
			musicPlayer.m_ActiveCoroutine = null;
			return false;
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
		FindReferences();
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
		float timer = 0f;
		float startVolume = m_AudioSource.volume;
		while (timer < m_FadeOutDuration)
		{
			m_AudioSource.volume = Mathf.Lerp(startVolume, 0f, timer / m_FadeOutDuration);
			timer += Time.deltaTime;
			yield return null;
		}
		m_AudioSource.volume = 0f;
		m_AudioSource.Stop();
		m_ActiveCoroutine = null;
	}

	private void OnValidate()
	{
		FindReferences();
	}

	protected virtual void FindReferences()
	{
		if (m_AudioSource == null)
		{
			m_AudioSource = GetComponent<AudioSource>();
		}
	}

	public MusicPlayer()
	{
		m_PlayOnInitialize = true;
		m_FadeOutDuration = 1f;
		m_Binder = new AEventBinder();
	}
}
