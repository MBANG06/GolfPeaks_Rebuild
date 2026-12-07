using System.Collections.Generic;
using UnityEngine;
using System;
public static class LocalizationCodes
{
	public const string ENGLISH = "en-US";

	public const string POLISH = "pl-PL";

	public const string FRENCH = "fr-FR";

	public const string GERMAN = "de-DE";

	public const string SPANISH = "es-ES";

	public const string PORTUGUESE = "pt-BR";

	public const string ITALIAN = "it-IT";

	public const string DUTCH = "nl-NL";

	public const string NORWEGIAN = "nb-NO";

	public const string SWEDISH = "sv-SE";

	public const string CZECH = "cs-CZ";

	public const string RUSSIAN = "ru-RU";

	public const string JAPANESE = "ja-JP";

	public const string CHINESE_S = "zh-CN";

	public const string CHINESE_T = "zh-TW";

	public const string KOREAN = "ko-KR";

	public const string DEFAULT = "en-US";

	public static List<string> LANGUAGE_ORDER;

	public static List<string> LATIN_LANGUAGES;

	static LocalizationCodes()
	{
		LANGUAGE_ORDER = new List<string>
		{
			ENGLISH,
			POLISH,
			FRENCH,
			GERMAN,
			SPANISH,
			PORTUGUESE,
			ITALIAN,
			DUTCH,
			NORWEGIAN,
			SWEDISH,
			CZECH,
			RUSSIAN,
			JAPANESE,
			CHINESE_S,
			CHINESE_T,
			KOREAN
		};
		LATIN_LANGUAGES = new List<string>
		{
			ENGLISH,
			POLISH,
			FRENCH,
			GERMAN,
			SPANISH,
			PORTUGUESE,
			ITALIAN,
			DUTCH,
			NORWEGIAN,
			SWEDISH,
			CZECH
		};
	}

	public static string GetCodeForLanguage(SystemLanguage language)
	{
		switch (language)
		{
		case SystemLanguage.Chinese:
		case SystemLanguage.ChineseSimplified:
			return CHINESE_S;
		case SystemLanguage.ChineseTraditional:
			return CHINESE_T;
		case SystemLanguage.Czech:
			return CZECH;
		case SystemLanguage.Dutch:
			return DUTCH;
		case SystemLanguage.English:
			return ENGLISH;
		case SystemLanguage.French:
			return FRENCH;
		case SystemLanguage.German:
			return GERMAN;
		case SystemLanguage.Italian:
			return ITALIAN;
		case SystemLanguage.Japanese:
			return JAPANESE;
		case SystemLanguage.Korean:
			return KOREAN;
		case SystemLanguage.Norwegian:
			return NORWEGIAN;
		case SystemLanguage.Polish:
			return POLISH;
		case SystemLanguage.Portuguese:
			return PORTUGUESE;
		case SystemLanguage.Russian:
			return RUSSIAN;
		case SystemLanguage.Spanish:
			return SPANISH;
		case SystemLanguage.Swedish:
			return SWEDISH;
		default:
			return DEFAULT;
		}
	}

	public static string GetPrevLanguage(string currentCode)
	{
		int num = LANGUAGE_ORDER.IndexOf(currentCode);
		if (num == -1)
		{
			return DEFAULT;
		}
		if (num == 0)
		{
			return LANGUAGE_ORDER[LANGUAGE_ORDER.Count - 1];
		}
		return LANGUAGE_ORDER[num - 1];
	}

	public static string GetNextLanguage(string currentCode)
	{
		int num = LANGUAGE_ORDER.IndexOf(currentCode);
		if (num == -1)
		{
			return DEFAULT;
		}
		if (num == LANGUAGE_ORDER.Count - 1)
		{
			return LANGUAGE_ORDER[0];
		}
		return LANGUAGE_ORDER[num + 1];
	}
}
