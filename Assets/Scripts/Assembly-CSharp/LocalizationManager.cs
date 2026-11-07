using System.Collections.Generic;
using System.Text.RegularExpressions;
using LSTools;
using System;using System.Collections;using System.Linq;using System.Runtime.CompilerServices;using UnityEngine;
public static class LocalizationManager
{
	public static AEvent LocalizationChanged;

	private static readonly Dictionary<string, Dictionary<string, string>> m_Dictionary;

	private static string m_Language;

	public const string RESOURCES_FOLDER = "Localization";

	public const string LOC_FOLDER = "Assets/Resources/Localization";

	private static readonly Regex MATCH_REGEX;

	public static string Language
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static void AutoLanguage()
	{
	}

	public static void Read(string path = "Assets/Resources/Localization")
	{
	}

	public static string Localize(string localizationKey)
	{
		return null;
	}

	public static string Localize(string localizationKey, params object[] args)
	{
		string format = Localize(localizationKey);
		return string.Format(format, args);
	}

	private static string ReplaceMarkers(string text)
	{
		return null;
	}

	public static Dictionary<string, string> GetLanguage(string code)
	{
		return null;
	}

	public static string GetTextForLanguage(string code, string key)
	{
		return null;
	}
}
