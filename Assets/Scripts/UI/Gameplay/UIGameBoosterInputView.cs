using System.Collections;
using TMPro;
using UnityEngine;

public class UIGameBoosterInputView : UIGameInputView
{
	[SerializeField]
	private TMP_Text m_CountText;

	[SerializeField]
	private CanvasGroup m_EmptyStateGroup;

	[SerializeField]
	private float m_EmptyAlpha = 0.45f;

	private Coroutine m_PulseCoroutine;

	public void SetCount(int count)
	{
		if (m_CountText != null)
		{
			m_CountText.text = count > 99 ? "99+" : count.ToString();
		}
		if (m_EmptyStateGroup != null)
		{
			m_EmptyStateGroup.alpha = count > 0 ? 1f : m_EmptyAlpha;
		}
	}

	public override void SetPalette(WorldPaletteData palette)
	{
		base.SetPalette(palette);
		if (palette != null && m_CountText != null)
		{
			m_CountText.color = palette.ButtonIconColor;
		}
	}

	public void PlayPulseFeedback()
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		if (m_PulseCoroutine != null)
		{
			StopCoroutine(m_PulseCoroutine);
		}
		m_PulseCoroutine = StartCoroutine(Cor_Pulse());
	}

	private IEnumerator Cor_Pulse()
	{
		float timer = 0f;
		const float duration = 0.3f;
		while (timer < duration)
		{
			float s = 1f + 0.22f * Mathf.Sin(timer / duration * Mathf.PI);
			RectTransform.localScale = new Vector3(s, s, 1f);
			timer += Time.deltaTime;
			yield return null;
		}
		RectTransform.localScale = Vector3.one;
		m_PulseCoroutine = null;
	}

	private void OnDisable()
	{
		if (m_PulseCoroutine != null)
		{
			StopCoroutine(m_PulseCoroutine);
			m_PulseCoroutine = null;
		}
		if (RectTransform != null)
		{
			RectTransform.localScale = Vector3.one;
		}
	}
}
