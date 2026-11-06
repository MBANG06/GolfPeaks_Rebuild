using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ES2Auto : MonoBehaviour
{
	public enum SaveEvent
	{
		OnDisable = 0,
		OnInterval = 1
	}

	public enum LoadEvent
	{
		OnAwake = 0,
		OnStart = 1,
		OnEnable = 2
	}

	[CompilerGenerated]
	private sealed class _003CSaveRoutine_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Auto _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSaveRoutine_003Ed__44(int _003C_003E1__state)
		{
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
	public bool saveOnDisable;

	[SerializeField]
	public bool saveOnInterval;

	[SerializeField]
	public float saveInterval;

	[SerializeField]
	public bool loadOnEnable;

	[SerializeField]
	public bool loadOnAwake;

	[SerializeField]
	public bool loadOnStart;

	[SerializeField]
	public bool isPlayMaker;

	[SerializeField]
	public string uniqueTag;

	[SerializeField]
	public bool savePosition;

	[SerializeField]
	public bool saveRotation;

	[SerializeField]
	public bool saveScale;

	[SerializeField]
	public bool saveMesh;

	[SerializeField]
	public bool saveSphereCollider;

	[SerializeField]
	public bool saveBoxCollider;

	[SerializeField]
	public bool saveCapsuleCollider;

	[SerializeField]
	public bool saveMeshCollider;

	[SerializeField]
	public string saveFile;

	[SerializeField]
	public ES2Settings.SaveLocation saveLocation;

	[SerializeField]
	public bool encrypt;

	[SerializeField]
	public string encryptionPassword;

	[SerializeField]
	public string webUsername;

	[SerializeField]
	public string webPassword;

	private bool isQuitting;

	public ES2Settings settings;

	private void SavePosition()
	{
	}

	private void LoadPosition()
	{
	}

	private void SaveRotation()
	{
	}

	private void LoadRotation()
	{
	}

	private void SaveScale()
	{
	}

	private void LoadScale()
	{
	}

	private void SaveMesh()
	{
	}

	private void LoadMesh()
	{
	}

	private void SaveSphereCollider()
	{
	}

	private void LoadSphereCollider()
	{
	}

	private void SaveCapsuleCollider()
	{
	}

	private void LoadCapsuleCollider()
	{
	}

	private void SaveBoxCollider()
	{
	}

	private void LoadBoxCollider()
	{
	}

	private void SaveMeshCollider()
	{
	}

	private void LoadMeshCollider()
	{
	}

	public void Save()
	{
	}

	public void Load()
	{
	}

	[IteratorStateMachine(typeof(_003CSaveRoutine_003Ed__44))]
	private IEnumerator SaveRoutine()
	{
		return null;
	}

	private void OnApplicationQuit()
	{
	}

	private void OnDisable()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private string GetFullFilename(string tagExtension)
	{
		return null;
	}

	private void InitializeSettings()
	{
	}
}
