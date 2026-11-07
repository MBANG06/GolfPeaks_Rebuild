using UnityEngine;
using System;
public class ES3AutoSaveMgr : MonoBehaviour, ISerializationCallbackReceiver
{
	public enum LoadEvent
	{
		None = 0,
		Awake = 1,
		Start = 2
	}

	public enum SaveEvent
	{
		None = 0,
		OnApplicationQuit = 1
	}

	public string key;

	public SaveEvent saveEvent;

	public LoadEvent loadEvent;

	public ES3SerializableSettings settings;

	public ES3AutoSave[] autoSaves;

	public void Save()
	{
	}

	public void Load()
	{
	}

	private void Start()
	{
		if (loadEvent == LoadEvent.Start)
		{
			Load();
		}
	}

	public void Awake()
	{
		if (loadEvent == LoadEvent.Awake)
		{
			Load();
		}
	}

	private void OnApplicationQuit()
	{
		if (saveEvent == SaveEvent.OnApplicationQuit)
		{
			Save();
		}
	}

	public void UpdateAutoSaves()
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
