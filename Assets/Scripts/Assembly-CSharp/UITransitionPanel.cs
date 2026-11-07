using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UITransitionPanel : AUIPanel
{
	[CompilerGenerated]
	private sealed class _003CCoroutine_Transition_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UITransitionPanel _003C_003E4__this;

		public Vector3 origin;

		public Color col;

		public bool show;

		private RectTransform _003Crt_003E5__2;

		private float _003Ctimer_003E5__3;

		private float _003Cfrom_003E5__4;

		private float _003Cto_003E5__5;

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
		public _003CCoroutine_Transition_003Ed__14(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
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

	public readonly AEvent OnFinished;

	[SerializeField]
	private Image m_TransitionImage;

	[SerializeField]
	private GameObject m_RaycastLock;

	private const float TRANSITION_DURATION = 1f;

	private const float TARGET_SCALE = 5000f;

	private const float HIDE_RAYCAST_DISABLE_PROGRESS = 0.5f;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public bool IsTransitioning { get; private set; }

	public override void Initialize()
	{
	}

	public void StartTransition(Vector3 origin, Color col, bool show)
	{
	}

	[IteratorStateMachine(typeof(_003CCoroutine_Transition_003Ed__14))]
	public IEnumerator Coroutine_Transition(Vector3 origin, Color col, bool show)
	{
		return null;
	}

	public void SetColor(Color col)
	{
	}
}
