using System;
using System.ComponentModel;
using System.IO;
using System.Text;
using ES3Internal;
using UnityEngine;

public class ES3Settings : ICloneable
{
	private static ES3Settings _defaults;

	[SerializeField]
	private ES3.Location _location;

	public string path;

	public ES3.EncryptionType encryptionType;

	public string encryptionPassword;

	public ES3.Directory directory;

	public ES3.Format format;

	public int bufferSize;

	public Encoding encoding = Encoding.UTF8;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool typeChecking;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool safeReflection;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES3.ReferenceMode memberReferenceMode;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES3.ReferenceMode referenceMode = ES3.ReferenceMode.ByRefAndValue;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public string[] assemblyNames;

	public ES3.Location location
	{
		get
		{
			if (_location == ES3.Location.File && Application.platform == RuntimePlatform.WebGLPlayer)
			{
				return ES3.Location.PlayerPrefs;
			}
			return _location;
		}
		set
		{
			_location = value;
		}
	}

	public string FullPath
	{
		get
		{
			string targetPath = string.IsNullOrEmpty(path) ? "SaveData.ES3" : path;
			if (IsAbsolute(targetPath) || location == ES3.Location.Resources)
			{
				return targetPath;
			}
			string baseDir = (directory == ES3.Directory.DataPath) ? Application.dataPath : Application.persistentDataPath;
			if (string.IsNullOrEmpty(baseDir))
			{
				return Path.GetFullPath(targetPath);
			}
			return Path.Combine(baseDir, targetPath);
		}
	}

	private void CopyInto(ES3Settings newSettings)
	{
		newSettings._location = _location;
		newSettings.directory = directory;
		newSettings.path = path;
		newSettings.encryptionType = encryptionType;
		newSettings.encryptionPassword = encryptionPassword;
		newSettings.format = format;
		newSettings.bufferSize = bufferSize;
		newSettings.encoding = encoding ?? Encoding.UTF8;
		newSettings.typeChecking = typeChecking;
		newSettings.safeReflection = safeReflection;
		newSettings.memberReferenceMode = memberReferenceMode;
		newSettings.referenceMode = referenceMode;
		newSettings.assemblyNames = (assemblyNames != null) ? (string[])assemblyNames.Clone() : null;
	}

	public ES3Settings()
	{
		ApplyDefaults();
	}

	public ES3Settings(string path)
		: this()
	{
		if (!string.IsNullOrEmpty(path))
		{
			this.path = path;
		}
	}

	public ES3Settings(string path, ES3Settings settings)
	{
		if (settings == null)
		{
			ApplyDefaults();
		}
		else
		{
			settings.CopyInto(this);
		}
		if (!string.IsNullOrEmpty(path))
		{
			this.path = path;
		}
	}

	public ES3Settings(ES3.EncryptionType encryptionType, string encryptionPassword)
		: this()
	{
		this.encryptionType = encryptionType;
		this.encryptionPassword = encryptionPassword;
	}

	public ES3Settings(string path, ES3.EncryptionType encryptionType, string encryptionPassword)
		: this()
	{
		if (!string.IsNullOrEmpty(path))
		{
			this.path = path;
		}
		this.encryptionType = encryptionType;
		this.encryptionPassword = encryptionPassword;
	}

	public ES3Settings(string path, ES3.EncryptionType encryptionType, string encryptionPassword, ES3Settings settings)
		: this(path, settings)
	{
		this.encryptionType = encryptionType;
		this.encryptionPassword = encryptionPassword;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES3Settings(bool applyDefaults)
	{
		if (applyDefaults)
		{
			ApplyDefaults();
		}
	}

	protected void ApplyDefaults()
	{
		if (_defaults == null)
		{
			LoadDefaults();
		}
		_defaults.CopyInto(this);
	}

	internal static void LoadDefaults()
	{
		ES3Settings defaults = new ES3Settings(false);
		defaults._location = ES3.Location.File;
		defaults.path = "SaveData.ES3";
		defaults.encryptionType = ES3.EncryptionType.None;
		defaults.encryptionPassword = "password";
		defaults.directory = ES3.Directory.PersistentDataPath;
		defaults.format = ES3.Format.JSON;
		defaults.bufferSize = 2048;
		defaults.encoding = Encoding.UTF8;
		defaults.typeChecking = true;
		defaults.safeReflection = true;
		defaults.memberReferenceMode = ES3.ReferenceMode.ByRef;
		defaults.referenceMode = ES3.ReferenceMode.ByRefAndValue;
		defaults.assemblyNames = new string[] { "Assembly-CSharp", "Assembly-CSharp-firstpass" };
		_defaults = defaults;
	}

	private static bool IsAbsolute(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		if (path[0] == '/' || path[0] == '\\')
		{
			return true;
		}
		if (path.Length > 1 && path[1] == ':')
		{
			return true;
		}
		return Path.IsPathRooted(path);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public object Clone()
	{
		ES3Settings clone = new ES3Settings(false);
		CopyInto(clone);
		return clone;
	}
}
