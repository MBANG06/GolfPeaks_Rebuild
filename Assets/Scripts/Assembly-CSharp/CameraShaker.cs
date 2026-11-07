using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraShaker : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShakeRoutine_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float duration;

		public float strength;

		public ShakeAxes axes;

		public CameraShaker _003C_003E4__this;

		private float _003Ctimer_003E5__2;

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
		public _003CShakeRoutine_003Ed__5(int _003C_003E1__state)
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

	public static CameraShaker Instance;

	private Camera camera;

	private Vector3 cameraPos;

	private void Awake()
	{
	}

	public void Shake(float duration, float strength, ShakeAxes axes = ShakeAxes.XY)
	{
		IEnumerator routine = ShakeRoutine(duration, strength, axes);
		Coroutine coroutine = StartCoroutine(routine);
	}

	[IteratorStateMachine(typeof(_003CShakeRoutine_003Ed__5))]
	private IEnumerator ShakeRoutine(float duration, float strength, ShakeAxes axes)
	{
		return null;
	}
}
