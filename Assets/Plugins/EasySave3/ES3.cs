using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ES3Internal;
using ES3Types;
using UnityEngine;

public static class ES3
{
	public enum Location
	{
		File = 0,
		PlayerPrefs = 1,
		Memory = 2,
		Resources = 3
	}

	public enum Directory
	{
		PersistentDataPath = 0,
		DataPath = 1
	}

	public enum EncryptionType
	{
		None = 0,
		AES = 1
	}

	public enum Format
	{
		JSON = 0
	}

	public enum ReferenceMode
	{
		ByRef = 0,
		ByValue = 1,
		ByRefAndValue = 2
	}

	public static string backupFileSuffix = ".bac";

	public static string temporaryFileSuffix = ".tmp";

	public static void Save<T>(string key, object value)
	{
		Save<T>(key, value, new ES3Settings());
	}

	public static void Save<T>(string key, object value, ES3Settings settings)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		ES3Storage.Save<T>(key, value, settings ?? new ES3Settings());
	}

	public static void Save<T>(string key, object value, string filePath)
	{
		Save<T>(key, value, new ES3Settings(filePath));
	}

	public static void Save<T>(string key, object value, string filePath, ES3Settings settings)
	{
		Save<T>(key, value, new ES3Settings(filePath, settings));
	}

	public static void SaveRaw(byte[] bytes)
	{
		SaveRaw(bytes, new ES3Settings());
	}

	public static void SaveRaw(byte[] bytes, string filePath)
	{
		SaveRaw(bytes, new ES3Settings(filePath));
	}

	public static void SaveRaw(byte[] bytes, string filePath, ES3Settings settings)
	{
		SaveRaw(bytes, new ES3Settings(filePath, settings));
	}

	public static void SaveRaw(byte[] bytes, ES3Settings settings)
	{
		ES3Storage.SaveRaw(bytes ?? new byte[0], settings ?? new ES3Settings());
	}

	public static void SaveRaw(string str)
	{
		SaveRaw(str, new ES3Settings());
	}

	public static void SaveRaw(string str, string filePath)
	{
		SaveRaw(str, new ES3Settings(filePath));
	}

	public static void SaveRaw(string str, string filePath, ES3Settings settings)
	{
		SaveRaw(str, new ES3Settings(filePath, settings));
	}

	public static void SaveRaw(string str, ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		Encoding encoding = ES3Storage.GetWriteEncoding(targetSettings);
		byte[] bytes = encoding.GetBytes(str ?? string.Empty);
		SaveRaw(bytes, targetSettings);
	}

	public static void AppendRaw(byte[] bytes)
	{
		AppendRaw(bytes, new ES3Settings());
	}

	public static void AppendRaw(byte[] bytes, string filePath, ES3Settings settings)
	{
		AppendRaw(bytes, new ES3Settings(filePath, settings));
	}

	public static void AppendRaw(byte[] bytes, ES3Settings settings)
	{
		ES3Storage.AppendRaw(bytes ?? new byte[0], settings ?? new ES3Settings());
	}

	public static void AppendRaw(string str)
	{
		AppendRaw(str, new ES3Settings());
	}

	public static void AppendRaw(string str, string filePath, ES3Settings settings)
	{
		AppendRaw(str, new ES3Settings(filePath, settings));
	}

	public static void AppendRaw(string str, ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		Encoding encoding = ES3Storage.GetWriteEncoding(targetSettings);
		byte[] bytes = encoding.GetBytes(str ?? string.Empty);
		AppendRaw(bytes, targetSettings);
	}

	public static void SaveImage(Texture2D texture, string imagePath)
	{
		SaveImage(texture, new ES3Settings(imagePath));
	}

	public static void SaveImage(Texture2D texture, string imagePath, ES3Settings settings)
	{
		SaveImage(texture, new ES3Settings(imagePath, settings));
	}

	public static void SaveImage(Texture2D texture, ES3Settings settings)
	{
	}

	public static T Load<T>(string key)
	{
		return Load<T>(key, new ES3Settings());
	}

	public static T Load<T>(string key, string filePath)
	{
		return Load<T>(key, new ES3Settings(filePath));
	}

	public static T Load<T>(string key, string filePath, ES3Settings settings)
	{
		return Load<T>(key, new ES3Settings(filePath, settings));
	}

	public static T Load<T>(string key, ES3Settings settings)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		return ES3Storage.Load<T>(key, settings ?? new ES3Settings());
	}

	public static T Load<T>(string key, T defaultValue)
	{
		return Load<T>(key, defaultValue, new ES3Settings());
	}

	public static T Load<T>(string key, string filePath, T defaultValue)
	{
		return Load<T>(key, defaultValue, new ES3Settings(filePath));
	}

	public static T Load<T>(string key, string filePath, T defaultValue, ES3Settings settings)
	{
		return Load<T>(key, defaultValue, new ES3Settings(filePath, settings));
	}

	public static T Load<T>(string key, T defaultValue, ES3Settings settings)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		return ES3Storage.Load<T>(key, defaultValue, settings ?? new ES3Settings());
	}

	public static void LoadInto<T>(string key, T obj) where T : class
	{
		LoadInto<T>(key, obj, new ES3Settings());
	}

	public static void LoadInto<T>(string key, string filePath, T obj) where T : class
	{
		LoadInto<T>(key, obj, new ES3Settings(filePath));
	}

	public static void LoadInto<T>(string key, string filePath, T obj, ES3Settings settings) where T : class
	{
		LoadInto<T>(key, obj, new ES3Settings(filePath, settings));
	}

	public static void LoadInto<T>(string key, T obj, ES3Settings settings) where T : class
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		ES3Storage.LoadInto<T>(key, obj, settings ?? new ES3Settings());
	}

	public static byte[] LoadRawBytes()
	{
		return LoadRawBytes(new ES3Settings());
	}

	public static byte[] LoadRawBytes(string filePath)
	{
		return LoadRawBytes(new ES3Settings(filePath));
	}

	public static byte[] LoadRawBytes(string filePath, ES3Settings settings)
	{
		return LoadRawBytes(new ES3Settings(filePath, settings));
	}

	public static byte[] LoadRawBytes(ES3Settings settings)
	{
		return ES3Storage.LoadRawBytes(settings ?? new ES3Settings());
	}

	public static string LoadRawString()
	{
		return LoadRawString(new ES3Settings());
	}

	public static string LoadRawString(string filePath)
	{
		return LoadRawString(new ES3Settings(filePath));
	}

	public static string LoadRawString(string filePath, ES3Settings settings)
	{
		return LoadRawString(new ES3Settings(filePath, settings));
	}

	public static string LoadRawString(ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		byte[] bytes = LoadRawBytes(targetSettings);
		return ES3Storage.DecodeString(bytes, targetSettings.encoding);
	}

	public static Texture2D LoadImage(string imagePath)
	{
		return LoadImage(new ES3Settings(imagePath));
	}

	public static Texture2D LoadImage(string imagePath, ES3Settings settings)
	{
		return LoadImage(new ES3Settings(imagePath, settings));
	}

	public static Texture2D LoadImage(ES3Settings settings)
	{
		if (!FileExists(settings))
		{
			return null;
		}
		byte[] bytes = LoadRawBytes(settings);
		return LoadImage(bytes);
	}

	public static Texture2D LoadImage(byte[] bytes)
	{
		return null;
	}

	public static AudioClip LoadAudio(string audioFilePath)
	{
		return null;
	}

	public static AudioClip LoadAudio(string audioFilePath, ES3Settings settings)
	{
		return null;
	}

	public static void DeleteFile()
	{
		DeleteFile(new ES3Settings());
	}

	public static void DeleteFile(string filePath)
	{
		DeleteFile(new ES3Settings(filePath));
	}

	public static void DeleteFile(string filePath, ES3Settings settings)
	{
		DeleteFile(new ES3Settings(filePath, settings));
	}

	public static void DeleteFile(ES3Settings settings)
	{
		ES3Storage.DeleteFile(settings ?? new ES3Settings());
	}

	public static void CopyFile(string oldFilePath, string newFilePath)
	{
		CopyFile(new ES3Settings(oldFilePath), new ES3Settings(newFilePath));
	}

	public static void CopyFile(string oldFilePath, string newFilePath, ES3Settings oldSettings, ES3Settings newSettings)
	{
		CopyFile(new ES3Settings(oldFilePath, oldSettings), new ES3Settings(newFilePath, newSettings));
	}

	public static void CopyFile(ES3Settings oldSettings, ES3Settings newSettings)
	{
		ES3Storage.CopyFile(oldSettings ?? new ES3Settings(), newSettings ?? new ES3Settings());
	}

	public static void RenameFile(string oldFilePath, string newFilePath)
	{
		RenameFile(new ES3Settings(oldFilePath), new ES3Settings(newFilePath));
	}

	public static void RenameFile(string oldFilePath, string newFilePath, ES3Settings oldSettings, ES3Settings newSettings)
	{
		RenameFile(new ES3Settings(oldFilePath, oldSettings), new ES3Settings(newFilePath, newSettings));
	}

	public static void RenameFile(ES3Settings oldSettings, ES3Settings newSettings)
	{
		ES3Storage.RenameFile(oldSettings ?? new ES3Settings(), newSettings ?? new ES3Settings());
	}

	public static void DeleteDirectory(string directoryPath)
	{
		ES3Storage.DeleteDirectory(directoryPath, new ES3Settings());
	}

	public static void DeleteDirectory(string directoryPath, ES3Settings settings)
	{
		ES3Storage.DeleteDirectory(directoryPath, settings ?? new ES3Settings());
	}

	public static void DeleteDirectory(ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		ES3Storage.DeleteDirectory(ES3Storage.GetDirectoryTargetPath(targetSettings), targetSettings);
	}

	public static void DeleteKey(string key)
	{
		DeleteKey(key, new ES3Settings());
	}

	public static void DeleteKey(string key, string filePath)
	{
		DeleteKey(key, new ES3Settings(filePath));
	}

	public static void DeleteKey(string key, string filePath, ES3Settings settings)
	{
		DeleteKey(key, new ES3Settings(filePath, settings));
	}

	public static void DeleteKey(string key, ES3Settings settings)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		ES3Storage.DeleteKey(key, settings ?? new ES3Settings());
	}

	public static bool KeyExists(string key)
	{
		return KeyExists(key, new ES3Settings());
	}

	public static bool KeyExists(string key, string filePath)
	{
		return KeyExists(key, new ES3Settings(filePath));
	}

	public static bool KeyExists(string key, string filePath, ES3Settings settings)
	{
		return KeyExists(key, new ES3Settings(filePath, settings));
	}

	public static bool KeyExists(string key, ES3Settings settings)
	{
		if (key == null)
		{
			return false;
		}
		return ES3Storage.KeyExists(key, settings ?? new ES3Settings());
	}

	public static bool FileExists()
	{
		return FileExists(new ES3Settings());
	}

	public static bool FileExists(string filePath)
	{
		return FileExists(new ES3Settings(filePath));
	}

	public static bool FileExists(string filePath, ES3Settings settings)
	{
		return FileExists(new ES3Settings(filePath, settings));
	}

	public static bool FileExists(ES3Settings settings)
	{
		return ES3Storage.FileExists(settings ?? new ES3Settings());
	}

	public static bool DirectoryExists(string folderPath)
	{
		return ES3Storage.DirectoryExists(folderPath, new ES3Settings());
	}

	public static bool DirectoryExists(string folderPath, ES3Settings settings)
	{
		return ES3Storage.DirectoryExists(folderPath, settings ?? new ES3Settings());
	}

	public static bool DirectoryExists(ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		return ES3Storage.DirectoryExists(ES3Storage.GetDirectoryTargetPath(targetSettings), targetSettings);
	}

	public static string[] GetKeys()
	{
		return GetKeys(new ES3Settings());
	}

	public static string[] GetKeys(string filePath)
	{
		return GetKeys(new ES3Settings(filePath));
	}

	public static string[] GetKeys(string filePath, ES3Settings settings)
	{
		return GetKeys(new ES3Settings(filePath, settings));
	}

	public static string[] GetKeys(ES3Settings settings)
	{
		return ES3Storage.GetKeys(settings ?? new ES3Settings());
	}

	public static string[] GetFiles()
	{
		return ES3Storage.GetFiles(string.Empty, new ES3Settings());
	}

	public static string[] GetFiles(string directoryPath)
	{
		return ES3Storage.GetFiles(directoryPath, new ES3Settings());
	}

	public static string[] GetFiles(string directoryPath, ES3Settings settings)
	{
		return ES3Storage.GetFiles(directoryPath, settings ?? new ES3Settings());
	}

	public static string[] GetFiles(ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		return ES3Storage.GetFiles(ES3Storage.GetDirectoryTargetPath(targetSettings), targetSettings);
	}

	public static string[] GetDirectories()
	{
		return ES3Storage.GetDirectories(string.Empty, new ES3Settings());
	}

	public static string[] GetDirectories(string directoryPath)
	{
		return ES3Storage.GetDirectories(directoryPath, new ES3Settings());
	}

	public static string[] GetDirectories(string directoryPath, ES3Settings settings)
	{
		return ES3Storage.GetDirectories(directoryPath, settings ?? new ES3Settings());
	}

	public static string[] GetDirectories(ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		return ES3Storage.GetDirectories(ES3Storage.GetDirectoryTargetPath(targetSettings), targetSettings);
	}

	public static void CreateBackup()
	{
		CreateBackup(new ES3Settings());
	}

	public static void CreateBackup(string filePath)
	{
		CreateBackup(new ES3Settings(filePath));
	}

	public static void CreateBackup(string filePath, ES3Settings settings)
	{
		CreateBackup(new ES3Settings(filePath, settings));
	}

	public static void CreateBackup(ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		if (!FileExists(targetSettings))
		{
			return;
		}
		string suffix = string.IsNullOrEmpty(backupFileSuffix) ? ".bac" : backupFileSuffix;
		string backupPath = (string.IsNullOrEmpty(targetSettings.path) ? "SaveData.ES3" : targetSettings.path) + suffix;
		CopyFile(targetSettings, new ES3Settings(backupPath, targetSettings));
	}

	public static bool RestoreBackup(string filePath)
	{
		return RestoreBackup(new ES3Settings(filePath));
	}

	public static bool RestoreBackup(string filePath, ES3Settings settings)
	{
		return RestoreBackup(new ES3Settings(filePath, settings));
	}

	public static bool RestoreBackup(ES3Settings settings)
	{
		ES3Settings targetSettings = settings ?? new ES3Settings();
		string suffix = string.IsNullOrEmpty(backupFileSuffix) ? ".bac" : backupFileSuffix;
		string backupPath = (string.IsNullOrEmpty(targetSettings.path) ? "SaveData.ES3" : targetSettings.path) + suffix;
		ES3Settings backupSettings = new ES3Settings(backupPath, targetSettings);
		if (!FileExists(backupSettings))
		{
			return false;
		}
		RenameFile(backupSettings, targetSettings);
		return true;
	}

	public static DateTime GetTimestamp()
	{
		return GetTimestamp(new ES3Settings());
	}

	public static DateTime GetTimestamp(string filePath)
	{
		return GetTimestamp(new ES3Settings(filePath));
	}

	public static DateTime GetTimestamp(string filePath, ES3Settings settings)
	{
		return GetTimestamp(new ES3Settings(filePath, settings));
	}

	public static DateTime GetTimestamp(ES3Settings settings)
	{
		return ES3Storage.GetTimestamp(settings ?? new ES3Settings());
	}

	public static void Init()
	{
		ES3Settings.LoadDefaults();
		ES3TypeMgr.Init();
	}
}

namespace ES3Internal
{
	internal static class ES3Storage
	{
		private enum JsonKind
		{
			Null = 0,
			Bool = 1,
			Number = 2,
			String = 3,
			Array = 4,
			Object = 5
		}

		private sealed class JsonNode
		{
			public JsonKind Kind;

			public bool BoolValue;

			public string TextValue;

			public List<JsonNode> ArrayValue;

			public Dictionary<string, JsonNode> ObjectValue;

			public static JsonNode Null()
			{
				return new JsonNode { Kind = JsonKind.Null };
			}

			public static JsonNode FromBool(bool value)
			{
				return new JsonNode { Kind = JsonKind.Bool, BoolValue = value };
			}

			public static JsonNode FromNumber(string raw)
			{
				return new JsonNode { Kind = JsonKind.Number, TextValue = raw };
			}

			public static JsonNode FromString(string value)
			{
				return new JsonNode { Kind = JsonKind.String, TextValue = value };
			}

			public static JsonNode FromArray(List<JsonNode> items)
			{
				return new JsonNode { Kind = JsonKind.Array, ArrayValue = items };
			}

			public static JsonNode FromObject(Dictionary<string, JsonNode> map)
			{
				return new JsonNode { Kind = JsonKind.Object, ObjectValue = map };
			}
		}

		private struct JsonParser
		{
			private readonly string src;

			private int pos;

			public JsonParser(string text)
			{
				src = text ?? string.Empty;
				pos = (src.Length > 0 && src[0] == '\uFEFF') ? 1 : 0;
			}

			public JsonNode ParseRoot()
			{
				SkipWhitespace();
				if (pos >= src.Length)
				{
					throw new FormatException("Empty JSON input.");
				}
				JsonNode root = ParseValue(0);
				SkipWhitespace();
				if (pos != src.Length)
				{
					throw new FormatException("Unexpected trailing characters in JSON.");
				}
				return root;
			}

			private void SkipWhitespace()
			{
				while (pos < src.Length)
				{
					char c = src[pos];
					if (c == ' ' || c == '\t' || c == '\r' || c == '\n')
					{
						pos++;
					}
					else
					{
						break;
					}
				}
			}

			private JsonNode ParseValue(int depth)
			{
				if (depth > 64)
				{
					throw new FormatException("Maximum JSON nesting depth exceeded.");
				}
				SkipWhitespace();
				if (pos >= src.Length)
				{
					throw new FormatException("Unexpected end of JSON input.");
				}
				char c = src[pos];
				if (c == '{')
				{
					return ParseObject(depth + 1);
				}
				if (c == '[')
				{
					return ParseArray(depth + 1);
				}
				if (c == '"')
				{
					return JsonNode.FromString(ParseString());
				}
				if (c == 't')
				{
					ExpectLiteral("true");
					return JsonNode.FromBool(true);
				}
				if (c == 'f')
				{
					ExpectLiteral("false");
					return JsonNode.FromBool(false);
				}
				if (c == 'n')
				{
					ExpectLiteral("null");
					return JsonNode.Null();
				}
				if (c == '-' || (c >= '0' && c <= '9'))
				{
					return ParseNumber();
				}
				throw new FormatException("Unexpected character in JSON at position " + pos + ".");
			}

			private void ExpectLiteral(string literal)
			{
				if (pos + literal.Length > src.Length)
				{
					throw new FormatException("Unexpected end of JSON literal.");
				}
				for (int i = 0; i < literal.Length; i++)
				{
					if (src[pos + i] != literal[i])
					{
						throw new FormatException("Invalid JSON literal at position " + pos + ".");
					}
				}
				pos += literal.Length;
			}

			private string ParseString()
			{
				if (pos >= src.Length || src[pos] != '"')
				{
					throw new FormatException("Expected '\"' at position " + pos + ".");
				}
				pos++;
				StringBuilder sb = new StringBuilder();
				int chunkStart = pos;
				while (pos < src.Length)
				{
					char c = src[pos++];
					if (c == '"')
					{
						if (pos - 1 > chunkStart)
						{
							sb.Append(src, chunkStart, pos - 1 - chunkStart);
						}
						return sb.ToString();
					}
					if (c < ' ')
					{
						throw new FormatException("Unescaped control character in JSON string.");
					}
					if (c == '\\')
					{
						if (pos - 1 > chunkStart)
						{
							sb.Append(src, chunkStart, pos - 1 - chunkStart);
						}
						if (pos >= src.Length)
						{
							throw new FormatException("Unterminated escape sequence in JSON string.");
						}
						char esc = src[pos++];
						switch (esc)
						{
							case '"':
								sb.Append('"');
								break;
							case '\\':
								sb.Append('\\');
								break;
							case '/':
								sb.Append('/');
								break;
							case 'b':
								sb.Append('\b');
								break;
							case 'f':
								sb.Append('\f');
								break;
							case 'n':
								sb.Append('\n');
								break;
							case 'r':
								sb.Append('\r');
								break;
							case 't':
								sb.Append('\t');
								break;
							case 'u':
								sb.Append(ParseHexEscape());
								break;
							default:
								throw new FormatException("Invalid escape sequence '\\" + esc + "' in JSON string.");
						}
						chunkStart = pos;
					}
				}
				throw new FormatException("Unterminated JSON string.");
			}

			private char ParseHexEscape()
			{
				if (pos + 4 > src.Length)
				{
					throw new FormatException("Incomplete \\u escape in JSON string.");
				}
				int code = 0;
				for (int i = 0; i < 4; i++)
				{
					char h = src[pos++];
					int digit;
					if (h >= '0' && h <= '9')
					{
						digit = h - '0';
					}
					else if (h >= 'a' && h <= 'f')
					{
						digit = 10 + (h - 'a');
					}
					else if (h >= 'A' && h <= 'F')
					{
						digit = 10 + (h - 'A');
					}
					else
					{
						throw new FormatException("Invalid hex digit in \\u escape.");
					}
					code = (code << 4) | digit;
				}
				return (char)code;
			}

			private JsonNode ParseNumber()
			{
				int start = pos;
				if (src[pos] == '-')
				{
					pos++;
				}
				if (pos >= src.Length)
				{
					throw new FormatException("Invalid JSON number.");
				}
				if (src[pos] == '0')
				{
					pos++;
					if (pos < src.Length && src[pos] >= '0' && src[pos] <= '9')
					{
						throw new FormatException("Leading zeros are not allowed in JSON numbers.");
					}
				}
				else if (src[pos] >= '1' && src[pos] <= '9')
				{
					while (pos < src.Length && src[pos] >= '0' && src[pos] <= '9')
					{
						pos++;
					}
				}
				else
				{
					throw new FormatException("Invalid JSON number at position " + pos + ".");
				}
				if (pos < src.Length && src[pos] == '.')
				{
					pos++;
					if (pos >= src.Length || src[pos] < '0' || src[pos] > '9')
					{
						throw new FormatException("Invalid fraction in JSON number.");
					}
					while (pos < src.Length && src[pos] >= '0' && src[pos] <= '9')
					{
						pos++;
					}
				}
				if (pos < src.Length && (src[pos] == 'e' || src[pos] == 'E'))
				{
					pos++;
					if (pos < src.Length && (src[pos] == '+' || src[pos] == '-'))
					{
						pos++;
					}
					if (pos >= src.Length || src[pos] < '0' || src[pos] > '9')
					{
						throw new FormatException("Invalid exponent in JSON number.");
					}
					while (pos < src.Length && src[pos] >= '0' && src[pos] <= '9')
					{
						pos++;
					}
				}
				return JsonNode.FromNumber(src.Substring(start, pos - start));
			}

			private JsonNode ParseArray(int depth)
			{
				pos++;
				List<JsonNode> items = new List<JsonNode>();
				SkipWhitespace();
				if (pos < src.Length && src[pos] == ']')
				{
					pos++;
					return JsonNode.FromArray(items);
				}
				while (true)
				{
					items.Add(ParseValue(depth));
					SkipWhitespace();
					if (pos >= src.Length)
					{
						throw new FormatException("Unterminated JSON array.");
					}
					char next = src[pos++];
					if (next == ']')
					{
						break;
					}
					if (next != ',')
					{
						throw new FormatException("Expected ',' or ']' in JSON array at position " + (pos - 1) + ".");
					}
				}
				return JsonNode.FromArray(items);
			}

			private JsonNode ParseObject(int depth)
			{
				pos++;
				Dictionary<string, JsonNode> map = new Dictionary<string, JsonNode>(StringComparer.Ordinal);
				SkipWhitespace();
				if (pos < src.Length && src[pos] == '}')
				{
					pos++;
					return JsonNode.FromObject(map);
				}
				while (true)
				{
					SkipWhitespace();
					string key = ParseString();
					SkipWhitespace();
					if (pos >= src.Length || src[pos] != ':')
					{
						throw new FormatException("Expected ':' after object key at position " + pos + ".");
					}
					pos++;
					JsonNode val = ParseValue(depth);
					map[key] = val;
					SkipWhitespace();
					if (pos >= src.Length)
					{
						throw new FormatException("Unterminated JSON object.");
					}
					char next = src[pos++];
					if (next == '}')
					{
						break;
					}
					if (next != ',')
					{
						throw new FormatException("Expected ',' or '}' in JSON object at position " + (pos - 1) + ".");
					}
				}
				return JsonNode.FromObject(map);
			}
		}

		private static readonly object SyncLock = new object();

		private static readonly List<WeakReference<ES3File>> ActiveFiles = new List<WeakReference<ES3File>>();

		private static readonly Dictionary<string, byte[]> MemoryStore = new Dictionary<string, byte[]>(StringComparer.Ordinal);

		private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

		internal static Encoding GetWriteEncoding(ES3Settings settings)
		{
			if (settings == null || settings.encoding == null || settings.encoding is UTF8Encoding)
			{
				return Utf8NoBom;
			}
			return settings.encoding;
		}

		internal static string DecodeString(byte[] bytes, Encoding encoding)
		{
			if (bytes == null || bytes.Length == 0)
			{
				return string.Empty;
			}
			Encoding enc = encoding ?? Utf8NoBom;
			string text = enc.GetString(bytes);
			if (text.Length > 0 && text[0] == '\uFEFF')
			{
				return text.Substring(1);
			}
			return text;
		}

		internal static void RegisterActiveFile(ES3File file)
		{
			if (file == null)
			{
				return;
			}
			lock (SyncLock)
			{
				for (int i = ActiveFiles.Count - 1; i >= 0; i--)
				{
					ES3File existing;
					if (!ActiveFiles[i].TryGetTarget(out existing))
					{
						ActiveFiles.RemoveAt(i);
					}
					else if (object.ReferenceEquals(existing, file))
					{
						return;
					}
				}
				ActiveFiles.Add(new WeakReference<ES3File>(file));
			}
		}

		private static bool TargetsMatch(ES3Settings a, ES3Settings b)
		{
			ES3Settings left = a ?? new ES3Settings();
			ES3Settings right = b ?? new ES3Settings();
			if (left.location != right.location)
			{
				return false;
			}
			string keyLeft = GetComparisonKey(left);
			string keyRight = GetComparisonKey(right);
			StringComparison cmp = (left.location == ES3.Location.File && Path.DirectorySeparatorChar == '\\')
				? StringComparison.OrdinalIgnoreCase
				: StringComparison.Ordinal;
			return string.Equals(keyLeft, keyRight, cmp);
		}

		private static string GetComparisonKey(ES3Settings settings)
		{
			if (settings.location == ES3.Location.File)
			{
				string fullPath = settings.FullPath;
				try
				{
					return Path.GetFullPath(fullPath);
				}
				catch
				{
					return fullPath;
				}
			}
			return string.IsNullOrEmpty(settings.path) ? "SaveData.ES3" : settings.path;
		}

		private static string GetStorageKey(ES3Settings settings)
		{
			if (settings.location == ES3.Location.File)
			{
				return settings.FullPath;
			}
			return string.IsNullOrEmpty(settings.path) ? "SaveData.ES3" : settings.path;
		}

		internal static void Save<T>(string key, object value, ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			ES3Data data = EncodeEntry<T>(value);
			lock (SyncLock)
			{
				Dictionary<string, ES3Data> entries = LoadAllEntriesInternal(target);
				entries[key] = data;
				WriteEntriesInternal(target, entries);
				ForEachMatchingActiveFile(target, delegate(ES3File file)
				{
					file.InternalSetEntry(key, data);
				});
			}
		}

		internal static T Load<T>(string key, ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (!FileExistsInternal(target))
				{
					throw new FileNotFoundException("File \"" + GetStorageKey(target) + "\" could not be found.");
				}
				Dictionary<string, ES3Data> entries = LoadAllEntriesInternal(target);
				ES3Data data;
				if (!entries.TryGetValue(key, out data))
				{
					throw new KeyNotFoundException("Key \"" + key + "\" was not found in \"" + GetStorageKey(target) + "\".");
				}
				return DecodeEntry<T>(data);
			}
		}

		internal static T Load<T>(string key, T defaultValue, ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (!FileExistsInternal(target))
				{
					return defaultValue;
				}
				Dictionary<string, ES3Data> entries = LoadAllEntriesInternal(target);
				ES3Data data;
				if (!entries.TryGetValue(key, out data))
				{
					return defaultValue;
				}
				return DecodeEntry<T>(data, defaultValue);
			}
		}

		internal static void LoadInto<T>(string key, T obj, ES3Settings settings) where T : class
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (!FileExistsInternal(target))
				{
					throw new FileNotFoundException("File \"" + GetStorageKey(target) + "\" could not be found.");
				}
				Dictionary<string, ES3Data> entries = LoadAllEntriesInternal(target);
				ES3Data data;
				if (!entries.TryGetValue(key, out data))
				{
					throw new KeyNotFoundException("Key \"" + key + "\" was not found in \"" + GetStorageKey(target) + "\".");
				}
				DecodeEntryInto<T>(data, obj);
			}
		}

		internal static bool KeyExists(string key, ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (!FileExistsInternal(target))
				{
					return false;
				}
				Dictionary<string, ES3Data> entries = LoadAllEntriesInternal(target);
				return entries.ContainsKey(key);
			}
		}

		internal static void DeleteKey(string key, ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (FileExistsInternal(target))
				{
					Dictionary<string, ES3Data> entries = LoadAllEntriesInternal(target);
					if (entries.Remove(key))
					{
						WriteEntriesInternal(target, entries);
					}
				}
				ForEachMatchingActiveFile(target, delegate(ES3File file)
				{
					file.InternalRemoveKey(key);
				});
			}
		}

		internal static string[] GetKeys(ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (!FileExistsInternal(target))
				{
					return new string[0];
				}
				Dictionary<string, ES3Data> entries = LoadAllEntriesInternal(target);
				string[] keys = new string[entries.Count];
				entries.Keys.CopyTo(keys, 0);
				return keys;
			}
		}

		internal static Dictionary<string, ES3Data> LoadAllEntries(ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				return LoadAllEntriesInternal(target);
			}
		}

		internal static void SyncCache(ES3Settings settings, Dictionary<string, ES3Data> cache, bool syncWithFile)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				int count = cache != null ? cache.Count : 0;
				if (count == 0 && !FileExistsInternal(target))
				{
					return;
				}
				Dictionary<string, ES3Data> entriesToWrite;
				if (syncWithFile)
				{
					entriesToWrite = new Dictionary<string, ES3Data>(cache ?? new Dictionary<string, ES3Data>(), StringComparer.Ordinal);
				}
				else
				{
					entriesToWrite = LoadAllEntriesInternal(target);
					if (cache != null)
					{
						foreach (KeyValuePair<string, ES3Data> kvp in cache)
						{
							entriesToWrite[kvp.Key] = kvp.Value;
						}
					}
				}
				WriteEntriesInternal(target, entriesToWrite);
				ForEachMatchingActiveFile(target, delegate(ES3File file)
				{
					if (!file.UsesCache(cache))
					{
						file.InternalReplaceAll(entriesToWrite);
					}
				});
			}
		}

		internal static bool FileExists(ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				return FileExistsInternal(target);
			}
		}

		internal static void DeleteFile(ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				DeleteFileInternal(target);
				ForEachMatchingActiveFile(target, delegate(ES3File file)
				{
					file.InternalClear();
				});
			}
		}

		internal static void CopyFile(ES3Settings oldSettings, ES3Settings newSettings)
		{
			ES3Settings src = oldSettings ?? new ES3Settings();
			ES3Settings dst = newSettings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (TargetsMatch(src, dst))
				{
					return;
				}
				if (!FileExistsInternal(src))
				{
					return;
				}
				byte[] bytes = ReadRawBytesInternal(src);
				WriteRawBytesInternal(dst, bytes);
				RefreshActiveFilesIfJson(dst, bytes);
			}
		}

		internal static void RenameFile(ES3Settings oldSettings, ES3Settings newSettings)
		{
			ES3Settings src = oldSettings ?? new ES3Settings();
			ES3Settings dst = newSettings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (TargetsMatch(src, dst))
				{
					return;
				}
				if (!FileExistsInternal(src))
				{
					return;
				}
				byte[] bytes = ReadRawBytesInternal(src);
				WriteRawBytesInternal(dst, bytes);
				DeleteFileInternal(src);
				ForEachMatchingActiveFile(src, delegate(ES3File file)
				{
					file.InternalClear();
				});
				RefreshActiveFilesIfJson(dst, bytes);
			}
		}

		internal static void SaveRaw(byte[] bytes, ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				WriteRawBytesInternal(target, bytes ?? new byte[0]);
				RefreshActiveFilesIfJson(target, bytes);
			}
		}

		internal static void AppendRaw(byte[] bytes, ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			byte[] appendData = bytes ?? new byte[0];
			lock (SyncLock)
			{
				byte[] combined;
				if (FileExistsInternal(target))
				{
					byte[] existing = ReadRawBytesInternal(target);
					combined = new byte[existing.Length + appendData.Length];
					Buffer.BlockCopy(existing, 0, combined, 0, existing.Length);
					Buffer.BlockCopy(appendData, 0, combined, existing.Length, appendData.Length);
				}
				else
				{
					combined = appendData;
				}
				WriteRawBytesInternal(target, combined);
			}
		}

		internal static byte[] LoadRawBytes(ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			lock (SyncLock)
			{
				if (!FileExistsInternal(target))
				{
					throw new FileNotFoundException("File \"" + GetStorageKey(target) + "\" could not be found.");
				}
				return ReadRawBytesInternal(target);
			}
		}

		internal static DateTime GetTimestamp(ES3Settings settings)
		{
			ES3Settings target = settings ?? new ES3Settings();
			if (target.location == ES3.Location.File)
			{
				string fullPath = target.FullPath;
				if (File.Exists(fullPath))
				{
					return File.GetLastWriteTimeUtc(fullPath);
				}
			}
			return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		}

		internal static bool DirectoryExists(string directoryPath, ES3Settings settings)
		{
			if (settings.location != ES3.Location.File)
			{
				return false;
			}
			string resolved = ResolveDirectoryPath(directoryPath, settings);
			return System.IO.Directory.Exists(resolved);
		}

		internal static void DeleteDirectory(string directoryPath, ES3Settings settings)
		{
			if (settings.location != ES3.Location.File)
			{
				return;
			}
			string resolved = ResolveDirectoryPath(directoryPath, settings);
			if (System.IO.Directory.Exists(resolved))
			{
				System.IO.Directory.Delete(resolved, true);
			}
		}

		internal static string[] GetFiles(string directoryPath, ES3Settings settings)
		{
			if (settings.location != ES3.Location.File)
			{
				return new string[0];
			}
			string resolved = ResolveDirectoryPath(directoryPath, settings);
			if (!System.IO.Directory.Exists(resolved))
			{
				return new string[0];
			}
			string[] fullPaths = System.IO.Directory.GetFiles(resolved);
			string[] names = new string[fullPaths.Length];
			for (int i = 0; i < fullPaths.Length; i++)
			{
				names[i] = Path.GetFileName(fullPaths[i]);
			}
			return names;
		}

		internal static string[] GetDirectories(string directoryPath, ES3Settings settings)
		{
			if (settings.location != ES3.Location.File)
			{
				return new string[0];
			}
			string resolved = ResolveDirectoryPath(directoryPath, settings);
			if (!System.IO.Directory.Exists(resolved))
			{
				return new string[0];
			}
			string[] fullPaths = System.IO.Directory.GetDirectories(resolved);
			string[] names = new string[fullPaths.Length];
			for (int i = 0; i < fullPaths.Length; i++)
			{
				names[i] = Path.GetFileName(fullPaths[i]);
			}
			return names;
		}

		internal static string GetDirectoryTargetPath(ES3Settings settings)
		{
			if (settings == null || string.IsNullOrEmpty(settings.path) || string.Equals(settings.path, "SaveData.ES3", StringComparison.OrdinalIgnoreCase))
			{
				return string.Empty;
			}
			string fullPath = settings.FullPath;
			if (System.IO.Directory.Exists(fullPath))
			{
				return settings.path;
			}
			if (File.Exists(fullPath) || Path.HasExtension(settings.path))
			{
				string dir = Path.GetDirectoryName(settings.path);
				return string.IsNullOrEmpty(dir) ? string.Empty : dir;
			}
			return settings.path;
		}

		private static string ResolveDirectoryPath(string directoryPath, ES3Settings settings)
		{
			if (string.IsNullOrEmpty(directoryPath))
			{
				ES3Settings baseSettings = new ES3Settings("SaveData.ES3", settings);
				string dir = Path.GetDirectoryName(baseSettings.FullPath);
				return string.IsNullOrEmpty(dir) ? "." : dir;
			}
			return new ES3Settings(directoryPath, settings).FullPath;
		}

		private static void ForEachMatchingActiveFile(ES3Settings target, Action<ES3File> action)
		{
			for (int i = ActiveFiles.Count - 1; i >= 0; i--)
			{
				ES3File file;
				if (!ActiveFiles[i].TryGetTarget(out file))
				{
					ActiveFiles.RemoveAt(i);
					continue;
				}
				if (file.InternalSyncWithFile && TargetsMatch(file.settings, target))
				{
					action(file);
				}
			}
		}

		private static void RefreshActiveFilesIfJson(ES3Settings target, byte[] bytes)
		{
			try
			{
				Dictionary<string, ES3Data> parsed = ParseEntries(bytes, target.encoding);
				ForEachMatchingActiveFile(target, delegate(ES3File file)
				{
					file.InternalReplaceAll(parsed);
				});
			}
			catch
			{
			}
		}

		private static Dictionary<string, ES3Data> LoadAllEntriesInternal(ES3Settings settings)
		{
			if (!FileExistsInternal(settings))
			{
				return new Dictionary<string, ES3Data>(StringComparer.Ordinal);
			}
			byte[] bytes = ReadRawBytesInternal(settings);
			return ParseEntries(bytes, settings.encoding);
		}

		private static void WriteEntriesInternal(ES3Settings settings, Dictionary<string, ES3Data> entries)
		{
			string doc = SerializeDocument(entries);
			byte[] bytes = GetWriteEncoding(settings).GetBytes(doc);
			WriteRawBytesInternal(settings, bytes);
		}

		private static bool FileExistsInternal(ES3Settings settings)
		{
			if (settings.location == ES3.Location.File)
			{
				return File.Exists(settings.FullPath);
			}
			if (settings.location == ES3.Location.PlayerPrefs)
			{
				return PlayerPrefs.HasKey(GetStorageKey(settings));
			}
			if (settings.location == ES3.Location.Memory)
			{
				return MemoryStore.ContainsKey(GetStorageKey(settings));
			}
			return false;
		}

		private static byte[] ReadRawBytesInternal(ES3Settings settings)
		{
			if (settings.location == ES3.Location.File)
			{
				return File.ReadAllBytes(settings.FullPath);
			}
			if (settings.location == ES3.Location.PlayerPrefs)
			{
				string raw = PlayerPrefs.GetString(GetStorageKey(settings), string.Empty);
				return GetWriteEncoding(settings).GetBytes(raw);
			}
			if (settings.location == ES3.Location.Memory)
			{
				byte[] data;
				if (MemoryStore.TryGetValue(GetStorageKey(settings), out data))
				{
					byte[] copy = new byte[data.Length];
					Buffer.BlockCopy(data, 0, copy, 0, data.Length);
					return copy;
				}
				return new byte[0];
			}
			return new byte[0];
		}

		private static void WriteRawBytesInternal(ES3Settings settings, byte[] bytes)
		{
			if (settings.location == ES3.Location.File)
			{
				string fullPath = settings.FullPath;
				string dir = Path.GetDirectoryName(fullPath);
				if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
				{
					System.IO.Directory.CreateDirectory(dir);
				}
				string tempSuffix = string.IsNullOrEmpty(ES3.temporaryFileSuffix) ? ".tmp" : ES3.temporaryFileSuffix;
				string tempPath = fullPath + tempSuffix;
				File.WriteAllBytes(tempPath, bytes);
				if (File.Exists(fullPath))
				{
					string rollbackPath = fullPath + ".bak";
					if (File.Exists(rollbackPath))
					{
						File.Delete(rollbackPath);
					}
					File.Move(fullPath, rollbackPath);
					try
					{
						File.Move(tempPath, fullPath);
						if (File.Exists(rollbackPath))
						{
							File.Delete(rollbackPath);
						}
					}
					catch
					{
						if (!File.Exists(fullPath) && File.Exists(rollbackPath))
						{
							File.Move(rollbackPath, fullPath);
						}
						throw;
					}
				}
				else
				{
					File.Move(tempPath, fullPath);
				}
				return;
			}
			if (settings.location == ES3.Location.PlayerPrefs)
			{
				string text = DecodeString(bytes, settings.encoding);
				PlayerPrefs.SetString(GetStorageKey(settings), text);
				PlayerPrefs.Save();
				return;
			}
			if (settings.location == ES3.Location.Memory)
			{
				byte[] copy = new byte[bytes.Length];
				Buffer.BlockCopy(bytes, 0, copy, 0, bytes.Length);
				MemoryStore[GetStorageKey(settings)] = copy;
			}
		}

		private static void DeleteFileInternal(ES3Settings settings)
		{
			if (settings.location == ES3.Location.File)
			{
				string fullPath = settings.FullPath;
				if (File.Exists(fullPath))
				{
					File.Delete(fullPath);
				}
				return;
			}
			if (settings.location == ES3.Location.PlayerPrefs)
			{
				string key = GetStorageKey(settings);
				if (PlayerPrefs.HasKey(key))
				{
					PlayerPrefs.DeleteKey(key);
					PlayerPrefs.Save();
				}
				return;
			}
			if (settings.location == ES3.Location.Memory)
			{
				MemoryStore.Remove(GetStorageKey(settings));
			}
		}

		internal static Dictionary<string, ES3Data> ParseEntries(byte[] bytes, Encoding encoding)
		{
			Dictionary<string, ES3Data> result = new Dictionary<string, ES3Data>(StringComparer.Ordinal);
			if (bytes == null || bytes.Length == 0)
			{
				return result;
			}
			string text = DecodeString(bytes, encoding);
			if (string.IsNullOrWhiteSpace(text))
			{
				return result;
			}
			JsonParser parser = new JsonParser(text);
			JsonNode root = parser.ParseRoot();
			if (root.Kind != JsonKind.Object || root.ObjectValue == null)
			{
				throw new FormatException("ES3 root JSON value must be an object.");
			}
			foreach (KeyValuePair<string, JsonNode> kvp in root.ObjectValue)
			{
				JsonNode entryNode = kvp.Value;
				JsonNode wrapped = entryNode;
				if (entryNode == null || entryNode.Kind != JsonKind.Object || entryNode.ObjectValue == null || !entryNode.ObjectValue.ContainsKey("__type") || !entryNode.ObjectValue.ContainsKey("value"))
				{
					object inferred = DecodePlainJson(entryNode);
					ES3Data data = EncodeEntry<object>(inferred);
					result[kvp.Key] = data;
				}
				else
				{
					StringBuilder sb = new StringBuilder();
					WriteCompactJson(sb, wrapped);
					byte[] entryBytes = Utf8NoBom.GetBytes(sb.ToString());
					result[kvp.Key] = new ES3Data((ES3Type)null, entryBytes);
				}
			}
			return result;
		}

		internal static string SerializeDocument(Dictionary<string, ES3Data> entries)
		{
			if (entries == null || entries.Count == 0)
			{
				return "{}";
			}
			StringBuilder sb = new StringBuilder();
			sb.Append("{\n");
			bool first = true;
			foreach (KeyValuePair<string, ES3Data> kvp in entries)
			{
				if (!first)
				{
					sb.Append(",\n");
				}
				first = false;
				sb.Append("  ");
				WriteEscapedString(sb, kvp.Key);
				sb.Append(": ");
				if (kvp.Value.bytes != null && kvp.Value.bytes.Length > 0)
				{
					sb.Append(Utf8NoBom.GetString(kvp.Value.bytes));
				}
				else
				{
					sb.Append("{\"__type\":\"null\",\"value\":null}");
				}
			}
			sb.Append("\n}");
			return sb.ToString();
		}

		internal static ES3Data EncodeEntry<T>(object value)
		{
			Type declaredType = typeof(T);
			object effectiveValue = value;
			Type actualType;
			if (effectiveValue == null)
			{
				actualType = (declaredType != typeof(object)) ? declaredType : null;
			}
			else if (declaredType == typeof(object) || declaredType.IsInterface || declaredType.IsAbstract || declaredType.IsAssignableFrom(effectiveValue.GetType()))
			{
				actualType = effectiveValue.GetType();
			}
			else
			{
				effectiveValue = ConvertValue(effectiveValue, declaredType);
				actualType = declaredType;
			}
			JsonNode entryNode = BuildEntryNode(actualType, effectiveValue);
			StringBuilder sb = new StringBuilder();
			WriteCompactJson(sb, entryNode);
			return new ES3Data((ES3Type)null, Utf8NoBom.GetBytes(sb.ToString()));
		}

		internal static T DecodeEntry<T>(ES3Data data)
		{
			JsonNode entryNode = ParseEntryNode(data);
			Type storedType = ExtractStoredType(entryNode);
			JsonNode valueNode = ExtractValueNode(entryNode);
			object decoded = DecodeValueNode(valueNode, storedType, typeof(T));
			return ConvertToTarget<T>(decoded);
		}

		internal static T DecodeEntry<T>(ES3Data data, T defaultValue)
		{
			JsonNode entryNode = ParseEntryNode(data);
			Type storedType = ExtractStoredType(entryNode);
			JsonNode valueNode = ExtractValueNode(entryNode);
			if (valueNode == null || valueNode.Kind == JsonKind.Null)
			{
				return defaultValue;
			}
			object decoded = DecodeValueNode(valueNode, storedType, typeof(T));
			if (decoded == null)
			{
				return defaultValue;
			}
			return ConvertToTarget<T>(decoded);
		}

		internal static Type DecodeEntryType(ES3Data data)
		{
			JsonNode entryNode = ParseEntryNode(data);
			return ExtractStoredType(entryNode);
		}

		internal static void DecodeEntryInto<T>(ES3Data data, T obj) where T : class
		{
			JsonNode entryNode = ParseEntryNode(data);
			Type storedType = ExtractStoredType(entryNode);
			JsonNode valueNode = ExtractValueNode(entryNode);
			if (valueNode == null || valueNode.Kind == JsonKind.Null)
			{
				return;
			}
			if (obj is IList targetList && !targetList.IsFixedSize)
			{
				object decoded = DecodeValueNode(valueNode, storedType ?? obj.GetType(), obj.GetType());
				if (decoded is IList srcList)
				{
					targetList.Clear();
					foreach (object item in srcList)
					{
						targetList.Add(item);
					}
					return;
				}
			}
			if (obj is IDictionary targetDict)
			{
				object decoded = DecodeValueNode(valueNode, storedType ?? obj.GetType(), obj.GetType());
				if (decoded is IDictionary srcDict)
				{
					targetDict.Clear();
					foreach (DictionaryEntry de in srcDict)
					{
						targetDict[de.Key] = de.Value;
					}
					return;
				}
			}
			if (valueNode.Kind == JsonKind.String)
			{
				JsonUtility.FromJsonOverwrite(valueNode.TextValue, obj);
			}
			else if (valueNode.Kind == JsonKind.Object)
			{
				StringBuilder sb = new StringBuilder();
				WriteCompactJson(sb, valueNode);
				JsonUtility.FromJsonOverwrite(sb.ToString(), obj);
			}
		}

		private static JsonNode ParseEntryNode(ES3Data data)
		{
			if (data.bytes == null || data.bytes.Length == 0)
			{
				return BuildEntryNode(null, null);
			}
			string json = Utf8NoBom.GetString(data.bytes);
			JsonParser parser = new JsonParser(json);
			JsonNode node = parser.ParseRoot();
			if (node.Kind != JsonKind.Object || node.ObjectValue == null)
			{
				throw new FormatException("Invalid ES3 entry payload.");
			}
			return node;
		}

		private static Type ExtractStoredType(JsonNode entryNode)
		{
			JsonNode typeNode;
			if (entryNode.ObjectValue != null && entryNode.ObjectValue.TryGetValue("__type", out typeNode) && typeNode != null && typeNode.Kind == JsonKind.String)
			{
				return ResolveTypeTag(typeNode.TextValue);
			}
			return null;
		}

		private static JsonNode ExtractValueNode(JsonNode entryNode)
		{
			JsonNode valNode;
			if (entryNode.ObjectValue != null && entryNode.ObjectValue.TryGetValue("value", out valNode))
			{
				return valNode;
			}
			return JsonNode.Null();
		}

		private static JsonNode BuildEntryNode(Type actualType, object value)
		{
			Dictionary<string, JsonNode> map = new Dictionary<string, JsonNode>(2, StringComparer.Ordinal);
			string tag = (actualType != null) ? GetTypeTag(actualType) : "null";
			map["__type"] = JsonNode.FromString(tag);
			map["value"] = (value == null) ? JsonNode.Null() : EncodeRawValueNode(actualType, value);
			return JsonNode.FromObject(map);
		}

		private static JsonNode EncodeRawValueNode(Type type, object value)
		{
			if (value == null)
			{
				return JsonNode.Null();
			}
			Type t = type ?? value.GetType();
			if (t == typeof(object))
			{
				return BuildEntryNode(value.GetType(), value);
			}
			if (t == typeof(bool))
			{
				return JsonNode.FromBool((bool)value);
			}
			if (t == typeof(int))
			{
				return JsonNode.FromNumber(((int)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(long))
			{
				return JsonNode.FromNumber(((long)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(short))
			{
				return JsonNode.FromNumber(((short)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(byte))
			{
				return JsonNode.FromNumber(((byte)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(sbyte))
			{
				return JsonNode.FromNumber(((sbyte)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(ushort))
			{
				return JsonNode.FromNumber(((ushort)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(uint))
			{
				return JsonNode.FromNumber(((uint)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(ulong))
			{
				return JsonNode.FromNumber(((ulong)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(float))
			{
				float f = (float)value;
				if (float.IsNaN(f))
				{
					return JsonNode.FromString("NaN");
				}
				if (float.IsPositiveInfinity(f))
				{
					return JsonNode.FromString("Infinity");
				}
				if (float.IsNegativeInfinity(f))
				{
					return JsonNode.FromString("-Infinity");
				}
				return JsonNode.FromNumber(f.ToString("G9", CultureInfo.InvariantCulture));
			}
			if (t == typeof(double))
			{
				double d = (double)value;
				if (double.IsNaN(d))
				{
					return JsonNode.FromString("NaN");
				}
				if (double.IsPositiveInfinity(d))
				{
					return JsonNode.FromString("Infinity");
				}
				if (double.IsNegativeInfinity(d))
				{
					return JsonNode.FromString("-Infinity");
				}
				return JsonNode.FromNumber(d.ToString("G17", CultureInfo.InvariantCulture));
			}
			if (t == typeof(decimal))
			{
				return JsonNode.FromNumber(((decimal)value).ToString(CultureInfo.InvariantCulture));
			}
			if (t == typeof(char))
			{
				return JsonNode.FromString(((char)value).ToString());
			}
			if (t == typeof(string))
			{
				return JsonNode.FromString((string)value);
			}
			if (t == typeof(DateTime))
			{
				return JsonNode.FromString(((DateTime)value).ToString("o", CultureInfo.InvariantCulture));
			}
			if (t == typeof(byte[]))
			{
				return JsonNode.FromString(Convert.ToBase64String((byte[])value));
			}
			if (t.IsEnum)
			{
				Type underlying = Enum.GetUnderlyingType(t);
				if (underlying == typeof(ulong))
				{
					return JsonNode.FromNumber(Convert.ToUInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
				}
				return JsonNode.FromNumber(Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
			}
			if (t.IsArray && t.GetArrayRank() == 1)
			{
				Type elemType = t.GetElementType();
				Array arr = (Array)value;
				List<JsonNode> items = new List<JsonNode>(arr.Length);
				for (int i = 0; i < arr.Length; i++)
				{
					object item = arr.GetValue(i);
					items.Add(EncodeRawValueNode(elemType, item));
				}
				return JsonNode.FromArray(items);
			}
			if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
			{
				Type elemType = t.GetGenericArguments()[0];
				IList list = (IList)value;
				List<JsonNode> items = new List<JsonNode>(list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					items.Add(EncodeRawValueNode(elemType, list[i]));
				}
				return JsonNode.FromArray(items);
			}
			if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Dictionary<,>) && t.GetGenericArguments()[0] == typeof(string))
			{
				Type valType = t.GetGenericArguments()[1];
				IDictionary dict = (IDictionary)value;
				Dictionary<string, JsonNode> objMap = new Dictionary<string, JsonNode>(dict.Count, StringComparer.Ordinal);
				foreach (DictionaryEntry de in dict)
				{
					objMap[(string)de.Key] = EncodeRawValueNode(valType, de.Value);
				}
				return JsonNode.FromObject(objMap);
			}
			return JsonNode.FromString(JsonUtility.ToJson(value));
		}

		private static string RequireScalarText(JsonNode valueNode, Type targetType)
		{
			if ((valueNode.Kind != JsonKind.Number && valueNode.Kind != JsonKind.String) || valueNode.TextValue == null)
			{
				throw new FormatException("Expected scalar JSON value for " + targetType.FullName + ".");
			}
			return valueNode.TextValue;
		}

		private static object DecodeValueNode(JsonNode valueNode, Type storedType, Type requestedType)
		{
			if (valueNode == null || valueNode.Kind == JsonKind.Null)
			{
				return null;
			}
			Type targetType = (storedType != null && storedType != typeof(object))
				? storedType
				: ((requestedType != null && requestedType != typeof(object)) ? requestedType : typeof(object));
			if (targetType == typeof(object))
			{
				if (valueNode.Kind == JsonKind.Object && valueNode.ObjectValue != null && valueNode.ObjectValue.ContainsKey("__type") && valueNode.ObjectValue.ContainsKey("value"))
				{
					Type innerType = ExtractStoredType(valueNode);
					JsonNode innerVal = ExtractValueNode(valueNode);
					return DecodeValueNode(innerVal, innerType, typeof(object));
				}
				return DecodePlainJson(valueNode);
			}
			if (targetType == typeof(bool))
			{
				if (valueNode.Kind == JsonKind.Bool)
				{
					return valueNode.BoolValue;
				}
				if (valueNode.Kind == JsonKind.String && valueNode.TextValue != null)
				{
					return bool.Parse(valueNode.TextValue);
				}
				if (valueNode.Kind == JsonKind.Number && valueNode.TextValue != null)
				{
					if (valueNode.TextValue == "1")
					{
						return true;
					}
					if (valueNode.TextValue == "0")
					{
						return false;
					}
				}
				throw new FormatException("Expected JSON bool for System.Boolean.");
			}
			if (targetType == typeof(int))
			{
				return int.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(long))
			{
				return long.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(short))
			{
				return short.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(byte))
			{
				return byte.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(sbyte))
			{
				return sbyte.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(ushort))
			{
				return ushort.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(uint))
			{
				return uint.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(ulong))
			{
				return ulong.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(float))
			{
				string scalarText = RequireScalarText(valueNode, targetType);
				if (valueNode.Kind == JsonKind.String)
				{
					if (scalarText == "NaN")
					{
						return float.NaN;
					}
					if (scalarText == "Infinity")
					{
						return float.PositiveInfinity;
					}
					if (scalarText == "-Infinity")
					{
						return float.NegativeInfinity;
					}
				}
				return float.Parse(scalarText, NumberStyles.Float, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(double))
			{
				string scalarText = RequireScalarText(valueNode, targetType);
				if (valueNode.Kind == JsonKind.String)
				{
					if (scalarText == "NaN")
					{
						return double.NaN;
					}
					if (scalarText == "Infinity")
					{
						return double.PositiveInfinity;
					}
					if (scalarText == "-Infinity")
					{
						return double.NegativeInfinity;
					}
				}
				return double.Parse(scalarText, NumberStyles.Float, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(decimal))
			{
				return decimal.Parse(RequireScalarText(valueNode, targetType), NumberStyles.Number, CultureInfo.InvariantCulture);
			}
			if (targetType == typeof(char))
			{
				if (valueNode.Kind != JsonKind.String)
				{
					throw new FormatException("Expected JSON string for System.Char.");
				}
				return !string.IsNullOrEmpty(valueNode.TextValue) ? valueNode.TextValue[0] : '\0';
			}
			if (targetType == typeof(string))
			{
				if (valueNode.Kind == JsonKind.String || valueNode.Kind == JsonKind.Number)
				{
					return valueNode.TextValue;
				}
				if (valueNode.Kind == JsonKind.Bool)
				{
					return valueNode.BoolValue ? "true" : "false";
				}
				throw new FormatException("Expected JSON string for System.String.");
			}
			if (targetType == typeof(DateTime))
			{
				if (valueNode.Kind != JsonKind.String || valueNode.TextValue == null)
				{
					throw new FormatException("Expected JSON string for System.DateTime.");
				}
				DateTime parsed;
				if (DateTime.TryParseExact(valueNode.TextValue, "o", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out parsed))
				{
					return parsed;
				}
				return DateTime.Parse(valueNode.TextValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
			}
			if (targetType == typeof(byte[]))
			{
				if (valueNode.Kind != JsonKind.String)
				{
					throw new FormatException("Expected base64 JSON string for System.Byte[].");
				}
				return Convert.FromBase64String(valueNode.TextValue ?? string.Empty);
			}
			if (targetType.IsEnum)
			{
				if (valueNode.Kind == JsonKind.String && valueNode.TextValue != null)
				{
					return Enum.Parse(targetType, valueNode.TextValue);
				}
				string enumText = RequireScalarText(valueNode, targetType);
				Type underlying = Enum.GetUnderlyingType(targetType);
				if (underlying == typeof(ulong))
				{
					return Enum.ToObject(targetType, ulong.Parse(enumText, NumberStyles.Integer, CultureInfo.InvariantCulture));
				}
				return Enum.ToObject(targetType, long.Parse(enumText, NumberStyles.Integer, CultureInfo.InvariantCulture));
			}
			if (targetType.IsArray && targetType.GetArrayRank() == 1)
			{
				if (valueNode.Kind != JsonKind.Array || valueNode.ArrayValue == null)
				{
					throw new FormatException("Expected JSON array for " + targetType.FullName + ".");
				}
				Type elemType = targetType.GetElementType();
				Array arr = Array.CreateInstance(elemType, valueNode.ArrayValue.Count);
				for (int i = 0; i < valueNode.ArrayValue.Count; i++)
				{
					object elem = DecodeValueNode(valueNode.ArrayValue[i], elemType, elemType);
					arr.SetValue(elem, i);
				}
				return arr;
			}
			if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(List<>))
			{
				if (valueNode.Kind != JsonKind.Array || valueNode.ArrayValue == null)
				{
					throw new FormatException("Expected JSON array for " + targetType.FullName + ".");
				}
				Type elemType = targetType.GetGenericArguments()[0];
				IList list = (IList)Activator.CreateInstance(targetType);
				for (int i = 0; i < valueNode.ArrayValue.Count; i++)
				{
					object elem = DecodeValueNode(valueNode.ArrayValue[i], elemType, elemType);
					list.Add(elem);
				}
				return list;
			}
			if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Dictionary<,>) && targetType.GetGenericArguments()[0] == typeof(string))
			{
				if (valueNode.Kind != JsonKind.Object || valueNode.ObjectValue == null)
				{
					throw new FormatException("Expected JSON object for " + targetType.FullName + ".");
				}
				Type valType = targetType.GetGenericArguments()[1];
				IDictionary dict = (IDictionary)Activator.CreateInstance(targetType);
				foreach (KeyValuePair<string, JsonNode> kvp in valueNode.ObjectValue)
				{
					dict[kvp.Key] = DecodeValueNode(kvp.Value, valType, valType);
				}
				return dict;
			}
			if (valueNode.Kind == JsonKind.String)
			{
				return JsonUtility.FromJson(valueNode.TextValue, targetType);
			}
			if (valueNode.Kind == JsonKind.Object)
			{
				StringBuilder sb = new StringBuilder();
				WriteCompactJson(sb, valueNode);
				return JsonUtility.FromJson(sb.ToString(), targetType);
			}
			throw new FormatException("Unsupported ES3 value format for type " + targetType.FullName + ".");
		}

		private static object DecodePlainJson(JsonNode node)
		{
			if (node == null || node.Kind == JsonKind.Null)
			{
				return null;
			}
			switch (node.Kind)
			{
				case JsonKind.Bool:
					return node.BoolValue;
				case JsonKind.String:
					return node.TextValue;
				case JsonKind.Number:
				{
					int iv;
					if (int.TryParse(node.TextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out iv))
					{
						return iv;
					}
					long lv;
					if (long.TryParse(node.TextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out lv))
					{
						return lv;
					}
					return double.Parse(node.TextValue, NumberStyles.Float, CultureInfo.InvariantCulture);
				}
				case JsonKind.Array:
				{
					List<object> list = new List<object>(node.ArrayValue.Count);
					for (int i = 0; i < node.ArrayValue.Count; i++)
					{
						list.Add(DecodePlainJson(node.ArrayValue[i]));
					}
					return list;
				}
				case JsonKind.Object:
				{
					Dictionary<string, object> dict = new Dictionary<string, object>(node.ObjectValue.Count, StringComparer.Ordinal);
					foreach (KeyValuePair<string, JsonNode> kvp in node.ObjectValue)
					{
						dict[kvp.Key] = DecodePlainJson(kvp.Value);
					}
					return dict;
				}
				default:
					return null;
			}
		}

		private static string GetTypeTag(Type t)
		{
			if (t == typeof(object))
			{
				return "System.Object";
			}
			if (t == typeof(bool))
			{
				return "System.Boolean";
			}
			if (t == typeof(int))
			{
				return "System.Int32";
			}
			if (t == typeof(long))
			{
				return "System.Int64";
			}
			if (t == typeof(short))
			{
				return "System.Int16";
			}
			if (t == typeof(byte))
			{
				return "System.Byte";
			}
			if (t == typeof(sbyte))
			{
				return "System.SByte";
			}
			if (t == typeof(ushort))
			{
				return "System.UInt16";
			}
			if (t == typeof(uint))
			{
				return "System.UInt32";
			}
			if (t == typeof(ulong))
			{
				return "System.UInt64";
			}
			if (t == typeof(float))
			{
				return "System.Single";
			}
			if (t == typeof(double))
			{
				return "System.Double";
			}
			if (t == typeof(decimal))
			{
				return "System.Decimal";
			}
			if (t == typeof(char))
			{
				return "System.Char";
			}
			if (t == typeof(string))
			{
				return "System.String";
			}
			if (t == typeof(DateTime))
			{
				return "System.DateTime";
			}
			if (t == typeof(byte[]))
			{
				return "System.Byte[]";
			}
			if (t.IsArray && t.GetArrayRank() == 1)
			{
				return GetTypeTag(t.GetElementType()) + "[]";
			}
			if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
			{
				return "List<" + GetTypeTag(t.GetGenericArguments()[0]) + ">";
			}
			if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Dictionary<,>) && t.GetGenericArguments()[0] == typeof(string))
			{
				return "Dict<" + GetTypeTag(t.GetGenericArguments()[1]) + ">";
			}
			if (t.IsEnum)
			{
				return "enum:" + t.AssemblyQualifiedName;
			}
			return "json:" + t.AssemblyQualifiedName;
		}

		private static Type ResolveTypeTag(string tag)
		{
			if (string.IsNullOrEmpty(tag) || tag == "null")
			{
				return null;
			}
			if (tag.EndsWith("[]", StringComparison.Ordinal))
			{
				if (tag == "System.Byte[]")
				{
					return typeof(byte[]);
				}
				Type elem = ResolveTypeTag(tag.Substring(0, tag.Length - 2));
				return (elem != null) ? elem.MakeArrayType() : null;
			}
			if (tag.StartsWith("List<", StringComparison.Ordinal) && tag.EndsWith(">", StringComparison.Ordinal))
			{
				Type elem = ResolveTypeTag(tag.Substring(5, tag.Length - 6));
				return (elem != null) ? typeof(List<>).MakeGenericType(elem) : null;
			}
			if (tag.StartsWith("Dict<", StringComparison.Ordinal) && tag.EndsWith(">", StringComparison.Ordinal))
			{
				Type val = ResolveTypeTag(tag.Substring(5, tag.Length - 6));
				return (val != null) ? typeof(Dictionary<,>).MakeGenericType(typeof(string), val) : null;
			}
			if (tag.StartsWith("enum:", StringComparison.Ordinal) || tag.StartsWith("json:", StringComparison.Ordinal))
			{
				return Type.GetType(tag.Substring(5));
			}
			switch (tag)
			{
				case "System.Object":
					return typeof(object);
				case "System.Boolean":
					return typeof(bool);
				case "System.Int32":
					return typeof(int);
				case "System.Int64":
					return typeof(long);
				case "System.Int16":
					return typeof(short);
				case "System.Byte":
					return typeof(byte);
				case "System.SByte":
					return typeof(sbyte);
				case "System.UInt16":
					return typeof(ushort);
				case "System.UInt32":
					return typeof(uint);
				case "System.UInt64":
					return typeof(ulong);
				case "System.Single":
					return typeof(float);
				case "System.Double":
					return typeof(double);
				case "System.Decimal":
					return typeof(decimal);
				case "System.Char":
					return typeof(char);
				case "System.String":
					return typeof(string);
				case "System.DateTime":
					return typeof(DateTime);
				default:
					return Type.GetType(tag);
			}
		}

		private static object ConvertValue(object value, Type targetType)
		{
			if (value == null)
			{
				return null;
			}
			if (targetType.IsInstanceOfType(value))
			{
				return value;
			}
			Type nullableUnderlying = Nullable.GetUnderlyingType(targetType);
			if (nullableUnderlying != null)
			{
				return ConvertValue(value, nullableUnderlying);
			}
			if (targetType.IsEnum)
			{
				if (value is string s)
				{
					return Enum.Parse(targetType, s);
				}
				return Enum.ToObject(targetType, Convert.ToInt64(value, CultureInfo.InvariantCulture));
			}
			if (targetType == typeof(DateTime) && value is string ds)
			{
				DateTime parsed;
				if (DateTime.TryParseExact(ds, "o", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out parsed))
				{
					return parsed;
				}
				return DateTime.Parse(ds, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
			}
			return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
		}

		private static T ConvertToTarget<T>(object decoded)
		{
			if (decoded == null)
			{
				return default(T);
			}
			if (decoded is T direct)
			{
				return direct;
			}
			return (T)ConvertValue(decoded, typeof(T));
		}

		private static void WriteCompactJson(StringBuilder sb, JsonNode node)
		{
			if (node == null || node.Kind == JsonKind.Null)
			{
				sb.Append("null");
				return;
			}
			switch (node.Kind)
			{
				case JsonKind.Bool:
					sb.Append(node.BoolValue ? "true" : "false");
					break;
				case JsonKind.Number:
					sb.Append(node.TextValue);
					break;
				case JsonKind.String:
					WriteEscapedString(sb, node.TextValue);
					break;
				case JsonKind.Array:
				{
					sb.Append('[');
					for (int i = 0; i < node.ArrayValue.Count; i++)
					{
						if (i > 0)
						{
							sb.Append(',');
						}
						WriteCompactJson(sb, node.ArrayValue[i]);
					}
					sb.Append(']');
					break;
				}
				case JsonKind.Object:
				{
					sb.Append('{');
					bool first = true;
					foreach (KeyValuePair<string, JsonNode> kvp in node.ObjectValue)
					{
						if (!first)
						{
							sb.Append(',');
						}
						first = false;
						WriteEscapedString(sb, kvp.Key);
						sb.Append(':');
						WriteCompactJson(sb, kvp.Value);
					}
					sb.Append('}');
					break;
				}
			}
		}

		private static void WriteEscapedString(StringBuilder sb, string value)
		{
			if (value == null)
			{
				sb.Append("null");
				return;
			}
			sb.Append('"');
			for (int i = 0; i < value.Length; i++)
			{
				char c = value[i];
				switch (c)
				{
					case '"':
						sb.Append("\\\"");
						break;
					case '\\':
						sb.Append("\\\\");
						break;
					case '\b':
						sb.Append("\\b");
						break;
					case '\f':
						sb.Append("\\f");
						break;
					case '\n':
						sb.Append("\\n");
						break;
					case '\r':
						sb.Append("\\r");
						break;
					case '\t':
						sb.Append("\\t");
						break;
					default:
						if (c < ' ')
						{
							sb.Append("\\u");
							sb.Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
						}
						else
						{
							sb.Append(c);
						}
						break;
				}
			}
			sb.Append('"');
		}
	}
}
