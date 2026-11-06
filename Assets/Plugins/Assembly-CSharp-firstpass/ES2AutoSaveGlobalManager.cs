using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ES2AutoSaveGlobalManager : MonoBehaviour
{
	public ES2AutoSave[] prefabArray;

	public HashSet<string> ids;
}
