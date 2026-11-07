using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;using System.IO;using System.Runtime.CompilerServices;using System.Threading;
[Serializable]
public class ES2AutoSaveManager : MonoBehaviour
{
	public enum LoadEvent
	{
		Start = 0,
		OnApplicationUnPause = 1,
		None = 2
	}

	public enum SaveEvent
	{
		OnApplicationQuit = 0,
		OnApplicationPause = 1,
		OnDisable = 2,
		None = 3
	}

	public LoadEvent loadEvent;

	public SaveEvent saveEvent;

	public string filePath;

	public new string tag;

	public bool encrypt;

	public string encryptionPassword;

	public ES2Settings.EncryptionType encryptionType;

	public bool deletePrefabsOnLoad;

	public bool convertPrefabsToSceneObjectsOnImport;

	public ES2AutoSave[] sceneObjects;

	private Dictionary<string, ES2AutoSave> autoSaves;

	private Dictionary<Transform, ES2AutoSave> transforms;

	[SerializeField]
	public ES2AutoSaveGlobalManager globalManager;

	[NonSerialized]
	public HashSet<string> ids;

	private static ES2AutoSaveManager _instance;

	public static ES2AutoSaveManager Instance => null;

	public void SetFilePath(string filePath)
	{
		this.filePath = filePath;
	}

	public void Awake()
	{
	}

	public void AddAutoSave(ES2AutoSave autoSave, string id)
	{
		((Dictionary<object, object>)(object)autoSaves)[(object)id] = autoSave;
		((Dictionary<object, object>)(object)transforms)[(object)autoSave.transform] = autoSave;
	}

	public ES2AutoSave GetAutoSave(string id)
	{
		return null;
	}

	public void AddChildAutoSave(ES2AutoSave autoSave, string id)
	{
		((Dictionary<object, object>)(object)transforms)[(object)autoSave.transform] = autoSave;
	}

	public void Save()
	{
	}

	public void Load()
	{
	}

	public void WriteAutoSaves(ES2Writer writer)
	{
	}

	private void WriteAutoSaveRecursive(Transform transform, ES2AutoSave autoSave, ES2Writer writer)
	{
	}

	private void WriteAutoSave(ES2AutoSave autoSave, Transform transform, ES2Writer writer)
	{
	}

	private void WriteVariableRecursive(ES2AutoSave autoSave, ES2AutoSaveVariableInfo variable, ES2Writer writer, object obj)
	{
	}

	public void ReadAutoSaves(ES2Reader reader)
	{
	}

	private bool ReadAutoSave(ES2Reader reader, ES2AutoSave autoSave = null)
	{
		return false;
	}

	private void ReadComponent(ES2AutoSave autoSave, ES2Reader reader)
	{
	}

	private void ReadVariableRecursive(ES2AutoSave autoSave, ES2AutoSaveVariableInfo variable, ES2Reader reader, object obj)
	{
	}

	protected void WriteAllComponents(ES2AutoSave autoSave, ES2Writer writer)
	{
	}

	public void Start()
	{
		if (loadEvent == LoadEvent.Start)
		{
			Load();
		}
	}

	public void OnApplicationPause(bool pause)
	{
		//IL_003c: Expected Obj, but got I4
		if (loadEvent == LoadEvent.OnApplicationUnPause)
		{
			bool flag = !pause;
			object obj = !flag;
			if (obj == null)
			{
				Load();
			}
		}
		if (saveEvent == SaveEvent.OnApplicationPause && pause)
		{
			Save();
		}
	}

	public void OnApplicationQuit()
	{
		if (saveEvent == SaveEvent.OnApplicationQuit)
		{
			Save();
		}
	}

	public void OnDisable()
	{
		if (saveEvent == SaveEvent.OnDisable)
		{
			Save();
		}
	}
}
