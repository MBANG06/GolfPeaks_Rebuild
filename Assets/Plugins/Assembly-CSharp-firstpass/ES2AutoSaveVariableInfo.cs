using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ES2AutoSaveVariableInfo : IES2Selectable
{
	[SerializeField]
	public string name;

	[SerializeField]
	public string id;

	[SerializeField]
	public string previousID;

	[SerializeField]
	public bool isComponent;

	[SerializeField]
	private bool _selected;

	[SerializeField]
	private bool saveButtonSelected;

	[SerializeField]
	public bool isProperty;

	public string assemblyQualifiedTypeName;

	public List<string> variableIDs;

	public GameObject gameObject;

	public ES2AutoSave _autoSave;

	public bool selected
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[SerializeField]
	public bool selectionChanged { get; set; }

	public bool buttonSelected
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool buttonSelectionChanged { get; set; }

	public ES2AutoSave autoSave
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public UnityEngine.Object undoRecordObject => null;

	public Type type
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool HasButtonSelectedVariables => false;

	public ES2AutoSaveVariableInfo()
	{
	}

	public ES2AutoSaveVariableInfo(string name, Type type, bool isProperty, ES2AutoSave autoSave, ES2AutoSaveVariableInfo previous)
	{
	}

	public ES2AutoSaveVariableInfo GetVariableInfo(string name)
	{
		return null;
	}

	public ES2AutoSaveVariableInfo AddVariableInfo(string name, Type type, bool isProperty, ES2AutoSave autoSave = null, ES2AutoSaveVariableInfo previous = null)
	{
		return null;
	}

	public void DeleteVariableInfo(string id)
	{
	}
}
