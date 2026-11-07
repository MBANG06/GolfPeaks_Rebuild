using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
public class ES2AutoSave : MonoBehaviour, IES2Selectable
{
	[SerializeField]
	public List<ES2AutoSaveVariableInfo> variableCache;

	[SerializeField]
	public List<ES2AutoSaveComponentInfo> components;

	[SerializeField]
	public ES2AutoSaveVariableInfo activeSelfVariable;

	[SerializeField]
	public ES2AutoSaveVariableInfo nameVariable;

	[SerializeField]
	public ES2AutoSaveVariableInfo tagVariable;

	[SerializeField]
	public ES2AutoSaveVariableInfo layerVariable;

	[SerializeField]
	public ES2AutoSaveVariableInfo parentVariable;

	[SerializeField]
	public string id;

	[SerializeField]
	public string prefabID;

	[SerializeField]
	public bool isInitialised;

	[SerializeField]
	public bool _selected;

	[SerializeField]
	public bool saveButtonSelected;

	[SerializeField]
	public Color color;

	[SerializeField]
	public new Transform transform;

	public UnityEngine.Object undoRecordObject 	{
		get
		{
			return this;
		}
	}

	public bool selected
{		get
		{
			return _selected;
		}
		set
		{
			_selected = value;
			selectionChanged = true;
		}
}
	public bool selectionChanged { get; set; }

	public bool buttonSelected
{		get
		{
			return saveButtonSelected;
		}
		set
		{
			saveButtonSelected = value;
			buttonSelectionChanged = true;
		}
}
	public bool buttonSelectionChanged { get; set; }

	public bool hasButtonSelectedComponents => false;

	public bool isPrefab 	=> false;
	public ES2AutoSaveVariableInfo GetCachedVariableInfo(string id)
	{
		return null;
	}

	public ES2AutoSaveVariableInfo CacheVariableInfo(ES2AutoSaveVariableInfo variable)
	{
		return null;
	}

	public void RemoveCachedVariableInfo(string id)
	{
	}

	public void Awake()
	{
	}

	public ES2AutoSaveComponentInfo GetComponentInfo(Component c)
	{
		return null;
	}

	public ES2AutoSaveComponentInfo GetComponentInfo(string id)
	{
		return null;
	}

	public ES2AutoSaveComponentInfo AddComponentInfo(ES2AutoSaveComponentInfo info)
	{
		return null;
	}

	public static ES2AutoSave AddAutoSave(GameObject go, Color color, bool hide, bool generateID, string id)
	{
		return null;
	}

	public static ES2AutoSave GetAutoSave(GameObject go)
	{
		return null;
	}

	public static string GenerateID()
	{
		return null;
	}
}
