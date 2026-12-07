using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using UnityEngine;
using UnityEngine.Networking;

[ExecuteInEditMode]
public class LocalizationSync : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoroutine_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public Action<UnityWebRequest> callback;

		private UnityWebRequest _003Cwww_003E5__2;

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
		public _003CCoroutine_003Ed__6(int _003C_003E1__state)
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
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public static AEvent OnNetworkReady;

	private static LocalizationSync m_Instance;

	public static LocalizationSync Instance
	{
		get
		{
			if (m_Instance == null)
			{
				GameObject gameObject = new GameObject("LocalizationSync");
				m_Instance = gameObject.AddComponent<LocalizationSync>();
				m_Instance.hideFlags = HideFlags.DontSave;
			}
			return m_Instance;
		}
	}

	public void OnDestroy()
	{
	}

	public static void Download(string url, Action<UnityWebRequest> callback)
	{
	}

	[IteratorStateMachine(typeof(_003CCoroutine_003Ed__6))]
	private static IEnumerator Coroutine(string url, Action<UnityWebRequest> callback)
	{
		return null;
	}

	public void DestroySelf()
	{
		GameObject obj = gameObject;
		UnityEngine.Object.DestroyImmediate(obj);
	}

	private static string CleanupText(string text)
	{
		return null;
	}
}
