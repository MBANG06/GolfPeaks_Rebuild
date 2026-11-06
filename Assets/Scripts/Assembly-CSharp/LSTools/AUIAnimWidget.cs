using System;
using UnityEngine;

namespace LSTools
{
	public abstract class AUIAnimWidget : AUIBehaviour
	{
		[Range(0.5f, 7f)]
		[SerializeField]
		protected float m_AnimationDuration;

		[NonSerialized]
		protected float m_AnimationStartTime;

		protected override void Update()
		{
		}

		protected override void HandleShow()
		{
		}

		private void UpdateAnimation()
		{
		}

		protected abstract void HandleAnimation(float ratio);
	}
}
