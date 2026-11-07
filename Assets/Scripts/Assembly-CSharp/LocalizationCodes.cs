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

	public static string GetCodeForLanguage(SystemLanguage language)
	{
		return null;
	}

	public static string GetPrevLanguage(string currentCode)
	{
		return null;
	}

	public static string GetNextLanguage(string currentCode)
	{
		return null;
	}
}
