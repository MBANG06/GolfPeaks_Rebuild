using System;
using System.Collections.Generic;
using System.Text;
using LSTools;
using UnityEngine;

public static class LocalizationManager
{
	public static AEvent LocalizationChanged = new AEvent();

	private static readonly Dictionary<string, Dictionary<string, string>> m_Dictionary = new Dictionary<string, Dictionary<string, string>>();

	private static string m_Language = DEFAULT_LANGUAGE;

	public const string RESOURCES_FOLDER = "Localization";

	public const string LOC_FOLDER = "Assets/Resources/Localization";

	private const string DEFAULT_LANGUAGE = "en-US";

	private const string LINE_BREAK_MARKER = "\\n";

	private const string LINE_BREAK = "\n";

	private const string MISSING_KEY_FORMAT = "{0}";

	private const string MISSING_LANGUAGE_FORMAT = "{1}";

	private const string DUPLICATE_KEY_FORMAT = "Duplicate localization key found: {0}";

	public static string Language
	{
		get
		{
			return m_Language;
		}
		set
		{
			m_Language = string.IsNullOrEmpty(value) ? DEFAULT_LANGUAGE : value;
			LocalizationChanged.Invoke();
		}
	}

	public static void AutoLanguage()
	{
		Language = DEFAULT_LANGUAGE;
	}

	public static void Read(string path = "Assets/Resources/Localization")
	{
		if (!Application.isPlaying && m_Dictionary != null)
		{
			m_Dictionary.Clear();
		}
		if (m_Dictionary.Count > 0)
		{
			return;
		}
		TextAsset[] array = Resources.LoadAll<TextAsset>(RESOURCES_FOLDER);
		for (int i = 0; i < array.Length; i++)
		{
			string text = ReplaceMarkers(array[i].text).Replace("\r\n", LINE_BREAK);
			string[] array2 = text.Split(new string[1] { LINE_BREAK }, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length < 2)
			{
				continue;
			}
			string[] array3 = SplitFields(array2[0].Trim());
			if (array3.Length < 2)
			{
				continue;
			}
			for (int j = 1; j < array3.Length; j++)
			{
				if (!m_Dictionary.ContainsKey(array3[j]))
				{
					m_Dictionary.Add(array3[j], new Dictionary<string, string>());
				}
			}
			for (int k = 1; k < array2.Length; k++)
			{
				string[] array4 = SplitFields(array2[k]);
				if (array4.Length < 2)
				{
					continue;
				}
				string text2 = array4[0];
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				int num = ((array4.Length < array3.Length) ? array4.Length : array3.Length);
				for (int l = 1; l < num; l++)
				{
					if (string.IsNullOrEmpty(array4[l]))
					{
						continue;
					}
					Dictionary<string, string> dictionary;
					if (!m_Dictionary.TryGetValue(array3[l], out dictionary))
					{
						continue;
					}
					if (dictionary.ContainsKey(text2))
					{
						Debug.LogErrorFormat(DUPLICATE_KEY_FORMAT, new object[1] { text2 });
						continue;
					}
					dictionary.Add(text2, array4[l]);
				}
			}
		}
	}

	public static string Localize(string localizationKey)
	{
		if (string.IsNullOrEmpty(localizationKey))
		{
			return string.Empty;
		}
		if (m_Dictionary.Count == 0)
		{
			Read(LOC_FOLDER);
		}
		if (!string.IsNullOrEmpty(m_Language) && m_Dictionary.TryGetValue(m_Language, out var dictionary))
		{
			if (dictionary.TryGetValue(localizationKey, out var localized) && !string.IsNullOrEmpty(localized))
			{
				return localized;
			}
		}
		if (m_Dictionary.TryGetValue(DEFAULT_LANGUAGE, out var defaultDictionary) && defaultDictionary.TryGetValue(localizationKey, out var fallback) && !string.IsNullOrEmpty(fallback))
		{
			return fallback;
		}
		if (string.IsNullOrEmpty(m_Language) || !m_Dictionary.ContainsKey(m_Language))
		{
			return string.Format(MISSING_LANGUAGE_FORMAT, m_Language ?? string.Empty, localizationKey);
		}
		return string.Format(MISSING_KEY_FORMAT, localizationKey);
	}

	public static string Localize(string localizationKey, params object[] args)
	{
		string format = Localize(localizationKey);
		if (args == null || args.Length == 0)
		{
			return format;
		}
		try
		{
			return string.Format(format, args);
		}
		catch (FormatException)
		{
			return format;
		}
	}

	private static string ReplaceMarkers(string text)
	{
		return text.Replace(LINE_BREAK_MARKER, LINE_BREAK);
	}

	public static Dictionary<string, string> GetLanguage(string code)
	{
		if (string.IsNullOrEmpty(code) || !m_Dictionary.ContainsKey(code))
		{
			return null;
		}
		return m_Dictionary[code];
	}

	public static string GetTextForLanguage(string code, string key)
	{
		if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(key) && m_Dictionary.ContainsKey(code))
		{
			Dictionary<string, string> dictionary;
			if (m_Dictionary.TryGetValue(code, out dictionary))
			{
				string text;
				if (dictionary.TryGetValue(key, out text) && text != string.Empty)
				{
					return text;
				}
			}
		}
		return string.Format(MISSING_KEY_FORMAT, key ?? string.Empty);
	}

	private static string[] SplitFields(string line)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < line.Length; i++)
		{
			char c = line[i];
			if (c == '"')
			{
				if (flag && i + 1 < line.Length && line[i + 1] == '"')
				{
					stringBuilder.Append('"');
					i++;
					continue;
				}
				flag = !flag;
				continue;
			}
			if (c == ',' && !flag)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Length = 0;
				continue;
			}
			stringBuilder.Append(c);
		}
		list.Add(stringBuilder.ToString());
		return list.ToArray();
	}
}
