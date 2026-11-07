using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;using GooglePlayGames.BasicApi;using GooglePlayGames.BasicApi.SavedGame;using UnityEngine;
public abstract class ACloudSaveManager
{
	[CompilerGenerated]
	private sealed class _003CRequestSaveMultipleTimes_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ACloudSaveManager _003C_003E4__this;

		private int _003Ci_003E5__2;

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
		public _003CRequestSaveMultipleTimes_003Ed__10(int _003C_003E1__state)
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

	public bool LoadFinished;

	public bool LoadSuccessful;

	public static bool CloudInitialized;

	public abstract void Initialize();

	public abstract void RequestSave();

	public abstract void UploadSave();

	public abstract void DeleteSave();

	public abstract void ShowCloudSaveUI();

	public byte[] GetRawData()
	{
		return null;
	}

	public void ApplyRawData(byte[] data)
	{
	}

	[IteratorStateMachine(typeof(_003CRequestSaveMultipleTimes_003Ed__10))]
	public IEnumerator RequestSaveMultipleTimes()
	{
		return null;
	}
}
