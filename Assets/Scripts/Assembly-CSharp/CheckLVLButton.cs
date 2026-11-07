using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using System;using System.IO;using System.Text;
public class CheckLVLButton : MonoBehaviour
{
	public TextAsset ServiceBinder;

	private string m_PublicKey_Base64;

	private string m_PublicKey_Modulus_Base64;

	private string m_PublicKey_Exponent_Base64;

	private RSAParameters m_PublicKey;

	private bool m_RunningOnAndroid;

	private AndroidJavaObject m_Activity;

	private AndroidJavaObject m_LVLCheckType;

	private AndroidJavaObject m_LVLCheck;

	private string m_ButtonMessage;

	private bool m_ButtonEnabled;

	private string m_PackageName;

	private int m_Nonce;

	private bool m_LVL_Received;

	private string m_ResponseCode_Received;

	private string m_PackageName_Received;

	private int m_Nonce_Received;

	private int m_VersionCode_Received;

	private string m_UserID_Received;

	private string m_Timestamp_Received;

	private int m_MaxRetry_Received;

	private string m_LicenceValidityTimestamp_Received;

	private string m_GracePeriodTimestamp_Received;

	private string m_UpdateTimestamp_Received;

	private string m_FileURL1_Received;

	private string m_FileURL2_Received;

	private string m_FileName1_Received;

	private string m_FileName2_Received;

	private int m_FileSize1_Received;

	private int m_FileSize2_Received;

	private string m_LicensingURL_Received;

	private void Start()
	{
	}

	private void LoadServiceBinder()
	{
	}

	private void OnGUI()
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

	private void Process()
	{
	}
}
