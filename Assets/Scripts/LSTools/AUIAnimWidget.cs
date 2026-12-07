using System;
using UnityEngine;

namespace LSTools
{
	public abstract class AUIAnimWidget : AUIBehaviour
	{
		[Range(0.5f, 7f)]
		[SerializeField]
		protected float m_AnimationDuration = 2f;

		[NonSerialized]
		protected float m_AnimationStartTime;

		protected override void Update()
		{
			if (IsVisible)
			{
				UpdateAnimation();
			}
		}

		protected override void HandleShow()
		{
			float time = Time.time;
			m_AnimationStartTime = time;
		}

		private void UpdateAnimation()
		{
			float ratio = ((Time.time - m_AnimationStartTime) % m_AnimationDuration) / m_AnimationDuration;
			HandleAnimation(ratio);
		}

		protected abstract void HandleAnimation(float ratio);
	}
}
