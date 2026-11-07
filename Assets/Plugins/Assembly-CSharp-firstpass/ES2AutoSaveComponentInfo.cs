using System;
using UnityEngine;

[Serializable]
public class ES2AutoSaveComponentInfo : ES2AutoSaveVariableInfo
{
	[SerializeField]
	public Component component;

	public ES2AutoSaveComponentInfo()
	{
	}

	public ES2AutoSaveComponentInfo(Component c, ES2AutoSave autoSave)
	{
		component = c;
		Type type = c.GetType();
		string assemblyQualifiedName = type.AssemblyQualifiedName;
		assemblyQualifiedTypeName = assemblyQualifiedName;
		Type type2 = base.type;
		string text = type2.Name;
		name = text;
		string text2 = ES2AutoSave.GenerateID();
		id = text2;
		_autoSave = autoSave;
		GameObject gameObject = autoSave.gameObject;
		base.gameObject = gameObject;
		isComponent = true;
	}

	public ES2AutoSaveComponentInfo(string name, Type type, ES2AutoSave autoSave)
	{
		component = autoSave;
		string assemblyQualifiedName = type.AssemblyQualifiedName;
		assemblyQualifiedTypeName = assemblyQualifiedName;
		base.name = name;
		string text = ES2AutoSave.GenerateID();
		id = text;
		_autoSave = autoSave;
		GameObject gameObject = autoSave.gameObject;
		base.gameObject = gameObject;
		isComponent = false;
		isProperty = true;
	}
}
