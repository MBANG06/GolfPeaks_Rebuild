using System.ComponentModel;
using UnityEngine;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2GlobalSettings : MonoBehaviour
{
	public static bool hasInitialized;

	public static ES2Settings.SaveLocation _defaultSaveLocation;

	public static ES2Settings.OptimizeMode defaultOptimizeMode;

	public static ES2Settings.Format defaultFormat;

	public static string defaultPCDataPath;

	public static string defaultMacDataPath;

	public static bool defaultEncrypt;

	public static string defaultEncryptionPassword;

	public static ES2Settings.EncryptionType defaultEncryptionType;

	public static string defaultWebUsername;

	public static string defaultWebPassword;

	public static string defaultWebFilename;

	public static int defaultBufferSize;

	public ES2Settings.SaveLocation saveLocation;

	public ES2Settings.OptimizeMode optimizeMode;

	public string PCDataPath;

	public string MacDataPath;

	public bool encrypt;

	public string encryptionPassword;

	public ES2Settings.EncryptionType encryptionType;

	public string webUsername;

	public string webPassword;

	public int bufferSize= 4098;

	public static ES2Settings.SaveLocation defaultSaveLocation
	{
		get
		{
			return ES2Settings.SaveLocation.PlayerPrefs;
		}
		set
		{
		}
	}

	public void Awake()
	{
	}
}
