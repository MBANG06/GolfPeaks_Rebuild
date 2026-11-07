using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using LSTools;
using UnityEngine;
using System.Text;
public class LicenseManager
{
	public readonly AEvent OnProcessingFinished;

	private SaveManager m_Save;

	private bool m_RunningOnAndroid;

	private AndroidJavaObject m_Activity;

	private AndroidJavaObject m_LVLCheck;

	private string m_PackageName;

	private int m_Nonce;

	private bool m_LVL_Received;

	private string m_ResponseCode_Received;

	private string m_PackageName_Received;

	private int m_Nonce_Received;

	private int m_VersionCode_Received;

	private string m_UserID_Received;

	private int m_MaxRetry_Received;

	private DateTime m_Timestamp_Received;

	private DateTime m_LicenceValidityTimestamp_Received;

	private DateTime m_GracePeriodTimestamp_Received;

	private DateTime m_UpdateTimestamp_Received;

	private string m_FileURL1_Received;

	private string m_FileURL2_Received;

	private string m_FileName1_Received;

	private string m_FileName2_Received;

	private int m_FileSize1_Received;

	private int m_FileSize2_Received;

	private string m_LicensingURL_Received;

	private static string LICENSEVALIDITY_TIMESTAMP_KEY;

	private static string GRACEPERIOD_TIMESTAMP_KEY;

	private static RSAParameters PUBLIC_KEY;

	public bool IsProcessingFinished { get; private set; }

	public LicenseManager(SaveManager save)
	{
	}

	public bool IsPermanentLicense()
	{
		return false;
	}

	private void HandleLicenseCheck()
	{
	}

	private void Process()
	{
	}

	private void HandleProcessingSuccessful()
	{
	}

	private void HandleInvalidLicense()
	{
	}

	private void ShowPaywall()
	{
	}

	private void ParseExtraData(string extraData)
	{
	}

	internal static Dictionary<string, string> DecodeExtras(string query)
	{
		return null;
	}

	private long ConvertEpochSecondsToTicks(long secs)
	{
		return 0L;
	}

	public override string ToString()
	{
		return null;
	}
}
