using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using System;
[RequireComponent(typeof(Text))]
public class LSDebug : MonoBehaviour
{
	private static LSDebug m_Instance;

	private static bool enableDebug;

	private static Text textDisplay;

	private static StringBuilder text;

	private static List<DebugWord> textList;

	private static StringBuilder tempSB;

	private static Vector3 tempV3;

	[RuntimeInitializeOnLoadMethod]
	private static void CreateSingleton()
	{
	}

	private void Reset()
	{
	}

	private void LateUpdate()
	{
	}

	public static void SetEnabled(bool set)
	{
	}

	private void CheckEnabled()
	{
		if (Input.GetKeyDown(KeyCode.KeypadMinus))
		{
			SetEnabled(set: false);
		}
	}

	public static void Write(string txt)
	{
	}

	public static void Write(string name, string value)
	{
	}

	public static void WriteLine(string txt)
	{
	}

	public static void WriteLine(string name, string value)
	{
	}

	public static void WriteLine(string txt, float duration)
	{
	}

	public static void WriteLine(string txt, string value, float duration)
	{
	}

	private static string PrepareLine(string name, string value)
	{
		return null;
	}

	private void AppendList()
	{
	}
}
