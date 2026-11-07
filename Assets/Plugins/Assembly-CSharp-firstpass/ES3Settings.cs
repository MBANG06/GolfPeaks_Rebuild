using System;
using System.ComponentModel;
using System.Text;
using UnityEngine;
using System.IO;using ES3Internal;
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

	public Encoding encoding= Encoding.UTF8;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool typeChecking;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool safeReflection;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES3.ReferenceMode memberReferenceMode;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES3.ReferenceMode referenceMode= ES3.ReferenceMode.ByRefAndValue;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public string[] assemblyNames;

	public ES3.Location location
{		get
		{
			//IL_0076: Expected Obj, but got I4
			ES3.Location result = _location;
			bool flag = _location == ES3.Location.File;
			object obj = !flag;
			if (obj == null)
			{
				RuntimePlatform platform = Application.platform;
				result = ((platform == RuntimePlatform.WebGLPlayer) ? ES3.Location.PlayerPrefs : _location);
			}
			return result;
		}
		set
		{
			_location = value;
		}
}
	public string FullPath => null;

	private void CopyInto(ES3Settings newSettings)
	{
		newSettings._location = _location;
		newSettings.directory = directory;
		newSettings.path = path;
		newSettings.encryptionType = encryptionType;
		newSettings.encryptionPassword = encryptionPassword;
		newSettings.bufferSize = bufferSize;
		newSettings.encoding = encoding;
		newSettings.typeChecking = typeChecking;
		newSettings.safeReflection = safeReflection;
		newSettings.memberReferenceMode = memberReferenceMode;
		newSettings.assemblyNames = assemblyNames;
	}

	public ES3Settings()
	{
		ApplyDefaults();
	}

	public ES3Settings(string path)
		: this()
	{
		this.path = path;
	}

	public ES3Settings(string path, ES3Settings settings)
	{
		settings?.CopyInto(this);
		this.path = path;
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
		this.path = path;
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
	}

	internal static void LoadDefaults()
	{
	}

	private static bool IsAbsolute(string path)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public object Clone()
	{
		return null;
	}
}
