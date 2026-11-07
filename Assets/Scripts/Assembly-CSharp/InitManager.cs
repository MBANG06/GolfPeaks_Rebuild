using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
public class InitManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedServiceInitCheck_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public InitManager _003C_003E4__this;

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
		public _003CDelayedServiceInitCheck_003Ed__7(int _003C_003E1__state)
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

	[SerializeField]
	private LevelData m_StartupLevel;

	private int m_GameServiceInitCounter;

	private const int GAME_SERVICE_INIT_ATTEMPTS = 5;

	private const float GAME_SERVICE_INIT_DELAY = 1f;

	private void Start()
	{
		Initialize();
		CheckServiceInit();
	}

	private void Initialize()
	{
	}

	private void CheckServiceInit()
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedServiceInitCheck_003Ed__7))]
	private IEnumerator DelayedServiceInitCheck()
	{
		return null;
	}

	private void LoadTargetScene()
	{
	}

	private void StartNewGame()
	{
	}

	private void HandleGameSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private void LoadMainMenu()
	{
	}

	private void HandleMenuSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}
}
