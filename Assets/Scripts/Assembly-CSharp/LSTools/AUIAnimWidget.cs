using System;
using UnityEngine;

namespace LSTools
{
	public abstract class AUIAnimWidget : AUIBehaviour
	{
		[Range(0.5f, 7f)]
		[SerializeField]
		protected float m_AnimationDuration= 2f;

		[NonSerialized]
		protected float m_AnimationStartTime;

		protected override void Update()
		{
		}

		protected override void HandleShow()
		{
			float time = Time.time;
			m_AnimationStartTime = time;
		}

		private void UpdateAnimation()
		{
		}

		protected abstract void HandleAnimation(float ratio);
	}
}
