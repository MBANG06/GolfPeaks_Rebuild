using System.ComponentModel;
using System;using UnityEngine;
public sealed class ES2Settings
{
	public enum OptimizeMode
	{
		Fast = 0,
		LowMemory = 1
	}

	public enum SaveLocation
	{
		PlayerPrefs = 0,
		File = 1,
		Resources = 2,
		Memory = 3
	}

	public enum Format
	{
		Binary = 0
	}

	public enum EncryptionType
	{
		AES128 = 0,
		Obfuscate = 1
	}

	public enum ES2FileMode
	{
		Create = 0,
		Append = 1,
		Open = 2
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2FilenameData filenameData;

	public SaveLocation saveLocation;

	public OptimizeMode optimizeMode;

	public Format format;

	public bool encrypt;

	public string encryptionPassword;

	public EncryptionType encryptionType;

	public string webUsername;

	public string webPassword;

	public string webFilename;

	public bool saveNormals;

	public bool saveUV;

	public bool saveUV2;

	public bool saveTangents;

	public bool saveSubmeshes;

	public bool saveSkinning;

	public bool saveColors;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public byte meshSettingsCount;

	public string name;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2FileMode fileMode;

	public int bufferSize;

	public string tag
{		get
		{
			return null;
		}
		set
		{
		}
}
	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool IsImageFile => false;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Init()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2Settings Clone()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2Settings Clone(string identifier)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public byte[] MeshSettingsToByteArray()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void MeshSettingsFromByteArray(byte[] bytes)
	{
	}

	public ES2Settings(string identifier)
	{
	}

	public ES2Settings(SaveLocation saveLocation)
	{
	}

	public ES2Settings()
	{
	}
}
