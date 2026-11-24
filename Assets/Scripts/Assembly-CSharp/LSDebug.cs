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

	private static StringBuilder tempSB = new StringBuilder();

	private static Vector3 tempV3;

	[RuntimeInitializeOnLoadMethod]
	private static void CreateSingleton()
	{
		if (m_Instance == null)
		{
			GameObject gameObject = new GameObject("LSDebug");
			m_Instance = gameObject.AddComponent<LSDebug>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			gameObject.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
			m_Instance.Reset();
		}
	}

	private void Reset()
	{
		transform.position = new Vector3(0f, 1f, 0f);
		textDisplay = GetComponent<Text>();
		textDisplay.text = string.Empty;
		textDisplay.fontSize = 10;
		textDisplay.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
		textDisplay = GetComponent<Text>();
		textDisplay.enabled = enableDebug;
		text = new StringBuilder();
		textList = new List<DebugWord>();
	}

	private void LateUpdate()
	{
		CheckEnabled();
		if (enableDebug)
		{
			AppendList();
			textDisplay.text = text.ToString();
			text.Remove(0, text.Length);
		}
	}

	public static void SetEnabled(bool set)
	{
		enableDebug = !enableDebug;
		textDisplay.enabled = enableDebug;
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
		text.Append(txt);
	}

	public static void Write(string name, string value)
	{
		text.Append(PrepareLine(name, value));
	}

	public static void WriteLine(string txt)
	{
		text.AppendLine(txt);
	}

	public static void WriteLine(string name, string value)
	{
		text.AppendLine(PrepareLine(name, value));
	}

	public static void WriteLine(string txt, float duration)
	{
		textList.Add(new DebugWord(txt, Time.realtimeSinceStartup + duration));
	}

	public static void WriteLine(string txt, string value, float duration)
	{
		textList.Add(new DebugWord(PrepareLine(txt, value), Time.realtimeSinceStartup + duration));
	}

	private static string PrepareLine(string name, string value)
	{
		tempSB.Remove(0, tempSB.Length);
		tempSB.Append(name);
		tempSB.Append(": ");
		tempSB.Append(value);
		return tempSB.ToString();
	}

	private void AppendList()
	{
		for (int i = 0; i < textList.Count; i++)
		{
			DebugWord debugWord = textList[i];
			if (Time.realtimeSinceStartup > debugWord.time)
			{
				textList.RemoveAt(i);
			}
			if (i < textList.Count)
			{
				text.AppendLine(textList[i].text);
			}
		}
	}
}
