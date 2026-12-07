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
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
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
			switch (_003C_003E1__state)
			{
			case 0:
				_003C_003E1__state = -1;
				_003Ctimer_003E5__2 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			default:
				return false;
			}
			if (_003Ctimer_003E5__2 < duration)
			{
				_003Ctimer_003E5__2 += Time.deltaTime;
				float num = strength * (1f - _003Ctimer_003E5__2 / duration);
				Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				float x = (((axes & ShakeAxes.X) != ShakeAxes.None) ? num : 0f);
				float y = (((axes & ShakeAxes.Y) != ShakeAxes.None) ? num : 0f);
				float z = (((axes & ShakeAxes.Z) != ShakeAxes.None) ? num : 0f);
				_003C_003E4__this.m_Camera.transform.localPosition = new Vector3(_003C_003E4__this.cameraPos.x + insideUnitSphere.x * x, _003C_003E4__this.cameraPos.y + insideUnitSphere.y * y, _003C_003E4__this.cameraPos.z + insideUnitSphere.z * z);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			_003C_003E4__this.m_Camera.transform.localPosition = _003C_003E4__this.cameraPos;
			_003C_003E4__this.m_ShakeCoroutine = null;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static CameraShaker Instance;

	private Camera m_Camera;

	private Vector3 cameraPos;

	private Coroutine m_ShakeCoroutine;

	private void Awake()
	{
		Instance = this;
		m_Camera = GetComponent<Camera>();
		cameraPos = m_Camera.transform.localPosition;
	}

	public void Shake(float duration, float strength, ShakeAxes axes = ShakeAxes.XY)
	{
		if (duration <= 0f || m_Camera == null)
		{
			return;
		}
		if (m_ShakeCoroutine != null)
		{
			StopCoroutine(m_ShakeCoroutine);
			m_Camera.transform.localPosition = cameraPos;
		}
		m_ShakeCoroutine = StartCoroutine(ShakeRoutine(duration, strength, axes));
	}

	[IteratorStateMachine(typeof(_003CShakeRoutine_003Ed__5))]
	private IEnumerator ShakeRoutine(float duration, float strength, ShakeAxes axes)
	{
		return new _003CShakeRoutine_003Ed__5(0)
		{
			_003C_003E4__this = this,
			duration = duration,
			strength = strength,
			axes = axes
		};
	}
}
