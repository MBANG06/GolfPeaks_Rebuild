using UnityEngine;
using System;using System.Collections.Generic;
[ExecuteInEditMode]
public class ES2Init : MonoBehaviour
{
	public void Awake()
	{
		Init();
	}

	public void Start()
	{
		bool isEditor = Application.isEditor;
		GameObject obj = gameObject;
		if (isEditor)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
		else
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	public static void Init()
	{
	}
}
