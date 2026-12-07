using System.Collections;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UITransitionPanel : AUIPanel
{
	public readonly AEvent OnFinished = new AEvent();

	[SerializeField]
	private Image m_TransitionImage;

	[SerializeField]
	private GameObject m_RaycastLock;

	private Coroutine m_TransitionCoroutine;

	private const float TRANSITION_DURATION = 1f;

	private const float TARGET_SCALE = 5000f;

	private const float HIDE_RAYCAST_DISABLE_PROGRESS = 0.5f;

	protected override bool m_InitializeVisible
	{
		get
		{
			return false;
		}
	}

	public bool IsTransitioning { get; private set; }

	public override void Initialize()
	{
		base.Initialize();
		if (m_TransitionImage != null)
		{
			m_TransitionImage.rectTransform.sizeDelta = Vector2.zero;
		}
		if (m_RaycastLock != null)
		{
			m_RaycastLock.SetActive(value: false);
		}
	}

	public void StartTransition(Vector3 origin, Color col, bool show)
	{
		if (m_TransitionCoroutine != null)
		{
			StopCoroutine(m_TransitionCoroutine);
			m_TransitionCoroutine = null;
		}
		if (m_RaycastLock != null)
		{
			m_RaycastLock.SetActive(value: true);
		}
		m_TransitionCoroutine = StartCoroutine(Coroutine_Transition(origin, col, show));
	}

	public IEnumerator Coroutine_Transition(Vector3 origin, Color col, bool show)
	{
		IsTransitioning = true;
		if (m_TransitionImage == null)
		{
			IsTransitioning = false;
			if (m_RaycastLock != null)
			{
				m_RaycastLock.SetActive(value: false);
			}
			m_TransitionCoroutine = null;
			OnFinished.Invoke();
			yield break;
		}
		RectTransform rt = m_TransitionImage.rectTransform;
		rt.position = origin;
		m_TransitionImage.color = col;
		float timer = 0f;
		float from = (show ? 0f : TARGET_SCALE);
		float to = (show ? TARGET_SCALE : 0f);
		while (timer < TRANSITION_DURATION)
		{
			if (!show && timer > HIDE_RAYCAST_DISABLE_PROGRESS && m_RaycastLock != null && m_RaycastLock.activeSelf)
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
		m_TransitionCoroutine = null;
		OnFinished.Invoke();
		if (m_RaycastLock != null)
		{
			m_RaycastLock.SetActive(value: false);
		}
	}

	public void SetColor(Color col)
	{
		if (m_TransitionImage != null)
		{
			m_TransitionImage.color = col;
		}
	}
}
