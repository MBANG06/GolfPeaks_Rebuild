using System.Collections;
using LSTools;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
	[SerializeField]
	private AudioSource m_AudioSource;

	[SerializeField]
	private bool m_PlayOnInitialize;

	[SerializeField]
	private float m_FadeOutDuration;

	[System.NonSerialized]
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
		if (m_PlayOnInitialize)
		{
			Play();
		}
	}

	public void Play()
	{
		StopFadeOut();
		if (m_AudioSource != null)
		{
			m_AudioSource.volume = 1f;
		}
		if (m_AudioManager != null)
		{
			m_AudioManager.PlaySource(m_AudioSource);
		}
	}

	public void PlayClip(AudioClip clip)
	{
		if (m_AudioSource == null)
		{
			return;
		}
		StopFadeOut();
		if (m_AudioSource.isPlaying && clip == m_AudioSource.clip)
		{
			m_AudioSource.volume = 1f;
			return;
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
		if (m_AudioSource == null)
		{
			return;
		}
		StopFadeOut();
		m_ActiveCoroutine = StartCoroutine(HandleFadeOut());
	}

	private void StopFadeOut()
	{
		if (m_ActiveCoroutine != null)
		{
			StopCoroutine(m_ActiveCoroutine);
			m_ActiveCoroutine = null;
		}
	}

	private IEnumerator HandleFadeOut()
	{
		float timer = 0f;
		float startVolume = m_AudioSource.volume;
		while (timer < m_FadeOutDuration)
		{
			if (m_AudioSource == null)
			{
				m_ActiveCoroutine = null;
				yield break;
			}
			m_AudioSource.volume = Mathf.Lerp(startVolume, 0f, m_FadeOutDuration > 0f ? timer / m_FadeOutDuration : 1f);
			timer += Time.deltaTime;
			yield return null;
		}
		if (m_AudioSource != null)
		{
			m_AudioSource.volume = 0f;
			m_AudioSource.Stop();
		}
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
