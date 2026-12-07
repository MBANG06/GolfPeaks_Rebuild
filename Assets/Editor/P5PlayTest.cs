using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class P5PlayTest
{
	private const string ScenePath = "Assets/Scenes/intro.unity";
	private const string OutputPath = "_Reconstruction/tmp/playtest.log";
	private const float Timeout = 60f;

	private static readonly List<string> Messages = new List<string>();
	private static float m_StartTime;
	private static bool m_Running;
	private static bool m_LogInstalled;
	private static bool m_HasErrors;

	public static void Run()
	{
		Messages.Clear();
		m_HasErrors = false;
		EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
		Application.logMessageReceived += HandleLog;
		m_LogInstalled = true;
		m_StartTime = (float)EditorApplication.timeSinceStartup;
		EditorApplication.playModeStateChanged += HandlePlayModeChanged;
		EditorApplication.isPlaying = true;
		EditorApplication.update += Tick;
		m_Running = true;
		Debug.Log("P5PlayTest: entering play mode with " + ScenePath);
	}

	private static void Tick()
	{
		if (!m_Running)
		{
			return;
		}
		float elapsed = (float)EditorApplication.timeSinceStartup - m_StartTime;
		if (elapsed < Timeout && EditorApplication.isPlaying)
		{
			return;
		}
		Finish("timeout after " + elapsed.ToString("F1") + "s");
	}

	private static void HandlePlayModeChanged(PlayModeStateChange state)
	{
		if (m_Running && state == PlayModeStateChange.EnteredEditMode)
		{
			Finish("play mode exited");
		}
	}

	private static void HandleLog(string condition, string stackTrace, LogType type)
	{
		string line = type + ": " + condition;
		if (type == LogType.Exception || type == LogType.Error)
		{
			m_HasErrors = true;
			line += "\n" + stackTrace;
		}
		Messages.Add(line);
	}

	private static void Finish(string reason)
	{
		m_Running = false;
		EditorApplication.update -= Tick;
		EditorApplication.playModeStateChanged -= HandlePlayModeChanged;
		if (m_LogInstalled)
		{
			Application.logMessageReceived -= HandleLog;
			m_LogInstalled = false;
		}
		if (EditorApplication.isPlaying)
		{
			EditorApplication.isPlaying = false;
		}
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("reason: " + reason);
		builder.AppendLine("messages: " + Messages.Count);
		foreach (string message in Messages)
		{
			builder.AppendLine(message);
		}
		string fullPath = Path.GetFullPath(OutputPath);
		Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
		File.WriteAllText(fullPath, builder.ToString());
		Debug.Log("P5PlayTest: " + reason + ", messages=" + Messages.Count + ", output=" + fullPath);
		EditorApplication.Exit(m_HasErrors ? 1 : 0);
	}
}
