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
	}

	public ES2AutoSaveComponentInfo(string name, Type type, ES2AutoSave autoSave)
	{
	}
}
