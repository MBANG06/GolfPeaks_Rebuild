using LSTools;
using UnityEngine;

public class UIGolfButton : UIButton
{
	[SerializeField]
	protected AudioSource m_ClickSFX;

	[SerializeField]
	protected Animator m_Animator;

	protected override void HandleButtonClicked()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
		PlayClickSound();
		base.HandleButtonClicked();
	}

	private void PlayClickSound()
	{
		if (!(m_ClickSFX != null))
		{
			return;
		}
		AudioClip clip = m_ClickSFX.clip;
		if (clip != null)
		{
			if (m_ClickSFX.isPlaying)
			{
				m_ClickSFX.Stop();
			}
			m_ClickSFX.Play();
		}
	}

	public void ResetAnimator()
	{
		if (m_Animator != null)
		{
			m_Animator.Rebind();
		}
	}
}
