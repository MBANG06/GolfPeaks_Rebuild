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
	}

	private void PlayClickSound()
	{
	}

	public void ResetAnimator()
	{
	}
}
