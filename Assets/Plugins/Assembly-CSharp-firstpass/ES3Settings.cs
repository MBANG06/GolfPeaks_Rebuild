using System;
using System.ComponentModel;
using System.Text;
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

	public Encoding encoding;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool typeChecking;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool safeReflection;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES3.ReferenceMode memberReferenceMode;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES3.ReferenceMode referenceMode;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public string[] assemblyNames;

	public ES3.Location location
	{
		get
		{
			return ES3.Location.File;
		}
		set
		{
		}
	}

	public string FullPath => null;

	private void CopyInto(ES3Settings newSettings)
	{
	}

	public ES3Settings()
	{
	}

	public ES3Settings(string path)
	{
	}

	public ES3Settings(string path, ES3Settings settings)
	{
	}

	public ES3Settings(ES3.EncryptionType encryptionType, string encryptionPassword)
	{
	}

	public ES3Settings(string path, ES3.EncryptionType encryptionType, string encryptionPassword)
	{
	}

	public ES3Settings(string path, ES3.EncryptionType encryptionType, string encryptionPassword, ES3Settings settings)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES3Settings(bool applyDefaults)
	{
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
