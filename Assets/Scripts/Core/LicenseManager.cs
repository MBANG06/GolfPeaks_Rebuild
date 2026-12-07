using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using LSTools;
using UnityEngine;
using UnityEngine.Networking;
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
		OnProcessingFinished = new AEvent();
		m_FileURL1_Received = string.Empty;
		m_FileURL2_Received = string.Empty;
		m_LicensingURL_Received = string.Empty;
		m_Save = save;
		HandleLicenseCheck();
	}

	public bool IsPermanentLicense()
	{
		if (!m_RunningOnAndroid)
		{
			return true;
		}
		return m_Save.Load<DateTime>(LICENSEVALIDITY_TIMESTAMP_KEY, DateTime.MinValue) == DateTime.MaxValue;
	}

	private void HandleLicenseCheck()
	{
		m_RunningOnAndroid = false;
		IsProcessingFinished = true;
		OnProcessingFinished.Invoke();
	}

	private void Process()
	{
		m_LVL_Received = true;
		if (m_LVLCheck == null)
		{
			m_PackageName_Received = string.Empty;
			HandleInvalidLicense();
			return;
		}
		int num = m_LVLCheck.Get<int>("responseCode");
		string data = m_LVLCheck.Get<string>("data");
		string signature = m_LVLCheck.Get<string>("signature");
		m_LVLCheck = null;
		m_ResponseCode_Received = num.ToString();
		if (num < 0 || string.IsNullOrEmpty(data) || string.IsNullOrEmpty(signature))
		{
			m_PackageName_Received = string.Empty;
			HandleInvalidLicense();
			return;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		byte[] rgbSignature = Convert.FromBase64String(signature);
		RSACryptoServiceProvider rsaCryptoServiceProvider = new RSACryptoServiceProvider();
		rsaCryptoServiceProvider.ImportParameters(PUBLIC_KEY);
		byte[] hash = new SHA1Managed().ComputeHash(bytes);
		if (!rsaCryptoServiceProvider.VerifyHash(hash, CryptoConfig.MapNameToOID("SHA1"), rgbSignature))
		{
			m_ResponseCode_Received = string.Empty;
			m_PackageName_Received = "Invalid LVL key!\nCheck the source...";
			HandleInvalidLicense();
			return;
		}
		int num2 = data.IndexOf(':');
		string text = ((num2 == -1) ? data : data.Substring(0, num2));
		string extraData = ((num2 == -1 || num2 + 1 >= data.Length) ? string.Empty : data.Substring(num2 + 1));
		string[] array = text.Split('|');
		if (array[0].CompareTo(num.ToString()) != 0)
		{
			m_ResponseCode_Received = string.Empty;
			m_PackageName_Received = "Invalid LVL response!";
			HandleInvalidLicense();
			return;
		}
		m_ResponseCode_Received = array[0];
		m_Nonce_Received = Convert.ToInt32(array[1]);
		m_PackageName_Received = array[2];
		m_VersionCode_Received = Convert.ToInt32(array[3]);
		m_UserID_Received = array[4];
		long secs = Convert.ToInt64(array[5]);
		m_Timestamp_Received = new DateTime(ConvertEpochSecondsToTicks(secs)).ToLocalTime();
		ParseExtraData(extraData);
		HandleProcessingSuccessful();
	}

	private void HandleProcessingSuccessful()
	{
		if (m_LicenceValidityTimestamp_Received.Subtract(m_Timestamp_Received).Ticks < 0)
		{
			ShowPaywall();
		}
		else
		{
			m_Save.Save<DateTime>(LICENSEVALIDITY_TIMESTAMP_KEY, m_LicenceValidityTimestamp_Received);
			m_Save.Save<DateTime>(GRACEPERIOD_TIMESTAMP_KEY, m_GracePeriodTimestamp_Received);
		}
		IsProcessingFinished = true;
		OnProcessingFinished.Invoke();
	}

	private void HandleInvalidLicense()
	{
		IsProcessingFinished = true;
		OnProcessingFinished.Invoke();
		if (!m_Save.IsSaveLoaded)
		{
			return;
		}
		DateTime dateTime = m_Save.Load<DateTime>(LICENSEVALIDITY_TIMESTAMP_KEY, DateTime.MinValue);
		if (dateTime == DateTime.MaxValue)
		{
			return;
		}
		DateTime now = DateTime.Now;
		if ((m_Save.Load<DateTime>(GRACEPERIOD_TIMESTAMP_KEY, DateTime.MinValue) - now).Ticks < 1)
		{
			ShowPaywall();
			return;
		}
		if ((dateTime - now).Ticks <= 0)
		{
			ShowPaywall();
		}
	}

	private void ShowPaywall()
	{
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.net.Uri"))
		{
			using (AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("parse", new object[]
			{
				m_LicensingURL_Received
			}))
			{
				using (AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.content.Intent", new object[]
				{
					"android.intent.action.VIEW",
					androidJavaObject
				}))
				{
					using (androidJavaObject2.Call<AndroidJavaObject>("setPackage", new object[]
					{
						"com.android.vending"
					}))
					{
						m_Activity.Call("startActivity", new object[]
						{
							androidJavaObject2
						});
					}
				}
			}
		}
	}

	private void ParseExtraData(string extraData)
	{
		if (string.IsNullOrEmpty(extraData))
		{
			return;
		}
		Dictionary<string, string> dictionary = DecodeExtras(extraData);
		m_MaxRetry_Received = (dictionary.ContainsKey("GR") ? Convert.ToInt32(dictionary["GR"]) : 0);
		m_LicenceValidityTimestamp_Received = (dictionary.ContainsKey("VT") ? new DateTime(ConvertEpochSecondsToTicks(Convert.ToInt64(dictionary["VT"]))).ToLocalTime() : DateTime.MinValue);
		m_GracePeriodTimestamp_Received = (dictionary.ContainsKey("GT") ? new DateTime(ConvertEpochSecondsToTicks(Convert.ToInt64(dictionary["GT"]))).ToLocalTime() : DateTime.MinValue);
		m_UpdateTimestamp_Received = (dictionary.ContainsKey("UT") ? new DateTime(ConvertEpochSecondsToTicks(Convert.ToInt64(dictionary["UT"]))).ToLocalTime() : DateTime.MinValue);
		m_FileURL1_Received = (dictionary.ContainsKey("FILE_URL1") ? dictionary["FILE_URL1"] : string.Empty);
		m_FileURL2_Received = (dictionary.ContainsKey("FILE_URL2") ? dictionary["FILE_URL2"] : string.Empty);
		m_FileName1_Received = (dictionary.ContainsKey("FILE_NAME1") ? dictionary["FILE_NAME1"] : null);
		m_FileName2_Received = (dictionary.ContainsKey("FILE_NAME2") ? dictionary["FILE_NAME2"] : null);
		m_FileSize1_Received = (dictionary.ContainsKey("FILE_SIZE1") ? Convert.ToInt32(dictionary["FILE_SIZE1"]) : 0);
		m_FileSize2_Received = (dictionary.ContainsKey("FILE_SIZE2") ? Convert.ToInt32(dictionary["FILE_SIZE2"]) : 0);
		m_LicensingURL_Received = (dictionary.ContainsKey("LU") ? dictionary["LU"] : string.Empty);
	}

	internal static Dictionary<string, string> DecodeExtras(string query)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int num = 0;
		bool flag = true;
		while (num <= query.Length)
		{
			int num2 = -1;
			int num3 = num;
			while (num3 != query.Length)
			{
				if (num2 == -1 && query[num3] == '=')
				{
					num3++;
					num2 = num3;
					continue;
				}
				if (query[num3] == '&')
				{
					break;
				}
				num3++;
			}
			if (num3 == query.Length)
			{
				num3 = -1;
			}
			int num4 = ((flag && query[num] == '?') ? (num + 1) : num);
			string key;
			string value;
			if (num2 == -1)
			{
				key = null;
				value = UnityWebRequest.UnEscapeURL(query.Substring(num4, ((num3 == -1) ? query.Length : num3) - num4));
			}
			else
			{
				key = UnityWebRequest.UnEscapeURL(query.Substring(num4, num2 - 1 - num4));
				value = UnityWebRequest.UnEscapeURL(query.Substring(num2, ((num3 == -1) ? query.Length : num3) - num2));
			}
			if (key != null)
			{
				dictionary[key] = value;
			}
			if (num3 == -1)
			{
				break;
			}
			num = num3 + 1;
			flag = false;
		}
		return dictionary;
	}

	private long ConvertEpochSecondsToTicks(long secs)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		long num = (DateTime.MaxValue.Ticks - dateTime.Ticks) / 10000;
		long num2 = Math.Max(secs, 0L);
		num2 = Math.Min(num2, num);
		return dateTime.Ticks + num2 * 10000;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (m_LVLCheck == null && !m_LVL_Received)
		{
			return stringBuilder.ToString();
		}
		stringBuilder.AppendLine("Requesting LVL response:");
		stringBuilder.AppendLine("Package name = ");
		stringBuilder.Append(m_PackageName);
		stringBuilder.AppendLine("Nonce = 0x");
		stringBuilder.Append(m_Nonce.ToString("X8"));
		stringBuilder.AppendLine(string.Empty);
		if (m_LVLCheck != null)
		{
			return stringBuilder.ToString();
		}
		if (!m_LVL_Received)
		{
			return stringBuilder.ToString();
		}
		stringBuilder.AppendLine("Received LVL response:");
		stringBuilder.AppendLine("Response code  = ").Append(m_ResponseCode_Received);
		stringBuilder.AppendLine("Package name   = ").Append(m_PackageName_Received);
		stringBuilder.AppendLine("Nonce = 0x").Append(m_Nonce_Received.ToString("X8"));
		stringBuilder.AppendLine("Version code   = ").Append(m_VersionCode_Received);
		stringBuilder.AppendLine("User ID        = ").Append(m_UserID_Received);
		stringBuilder.AppendLine("Timestamp      = ").Append(m_Timestamp_Received);
		stringBuilder.AppendLine("Max Retry      = ").Append(m_MaxRetry_Received);
		stringBuilder.AppendLine("License Validity = ").Append(m_LicenceValidityTimestamp_Received);
		stringBuilder.AppendLine("Grace Period   = ").Append(m_GracePeriodTimestamp_Received);
		stringBuilder.AppendLine("Update timestamp = ").Append(m_UpdateTimestamp_Received);
		stringBuilder.AppendLine("File URL 1     = ").Append(m_FileURL1_Received.Substring(0, Math.Min(m_FileURL1_Received.Length, 50))).Append("...");
		stringBuilder.AppendLine("File name 1    = ").Append(m_FileName1_Received);
		stringBuilder.AppendLine("File size 1    = ").Append(m_FileSize1_Received);
		stringBuilder.AppendLine("File URL 2     = ").Append(m_FileURL2_Received.Substring(0, Math.Min(m_FileURL2_Received.Length, 50))).Append("...");
		stringBuilder.AppendLine("File name 2    = ").Append(m_FileName2_Received);
		stringBuilder.AppendLine("File size 2    = ").Append(m_FileSize2_Received);
		stringBuilder.AppendLine("Licensing URL  = ").Append(m_LicensingURL_Received.Substring(0, Math.Min(m_LicensingURL_Received.Length, 50))).Append("...");
		return stringBuilder.ToString();
	}

	static LicenseManager()
	{
		LICENSEVALIDITY_TIMESTAMP_KEY = "lic_validity";
		GRACEPERIOD_TIMESTAMP_KEY = "lic_graceperiod";
		PUBLIC_KEY = new RSAParameters
		{
			Exponent = Convert.FromBase64String("AQAB"),
			Modulus = Convert.FromBase64String("MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAr5xe5wNqX8YKS0ksgD7WouVwUk8rqDhqZTAeVZ0c7HNOdj6W0oy4iOuvisTfGKzReLnb+VXnH6E2IlZlVfwcEZjCwO2MLfALz8fgU7aLNt3LdIp8pDzNCHH0hiT/H5FDhQmPpOnwsT8130W6u65NGDwFGJ4kaCihbXPR/iTqpp+iOB+lHkuJHygWDiqgB0dnOza11GLh4wlLQhNMvw342ZCrL6TE6Y0p3UfhvAJKpBHhdBsctlBzPlESI5FZZQ8F3oV5YQX6xI0bYlhyKUPLwPJ7LYyjuFNWC5vhQ1QbPuPsarZqJXh1Zllk3f/PL0mKg4Zrm310n55xGlhuQGF0sQIDAQAB")
		};
	}
}
