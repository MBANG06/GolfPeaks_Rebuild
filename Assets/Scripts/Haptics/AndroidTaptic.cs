using UnityEngine;
using System;
public class AndroidTaptic
{
	public static long LightDuration;

	public static long MediumDuration;

	public static long HeavyDuration;

	public static int LightAmplitude;

	public static int MediumAmplitude;

	public static int HeavyAmplitude;

	private static int _sdkVersion;

	private static long[] _successPattern;

	private static int[] _successPatternAmplitude;

	private static long[] _warningPattern;

	private static int[] _warningPatternAmplitude;

	private static long[] _failurePattern;

	private static int[] _failurePatternAmplitude;

	private static AndroidJavaClass UnityPlayer;

	private static AndroidJavaObject CurrentActivity;

	private static AndroidJavaObject AndroidVibrator;

	private static AndroidJavaClass VibrationEffectClass;

	private static AndroidJavaObject VibrationEffect;

	private void Vib()
	{
		Handheld.Vibrate();
	}

	public static void Vibrate()
	{
		AndroidVibrate(MediumDuration);
	}

	public static void Haptic(HapticTypes type)
	{
		switch (type)
		{
		case HapticTypes.Selection:
			AndroidVibrate(LightDuration, LightAmplitude);
			break;
		case HapticTypes.Success:
			AndroidVibrate(_successPattern, _successPatternAmplitude, -1);
			break;
		case HapticTypes.Warning:
			AndroidVibrate(_warningPattern, _warningPatternAmplitude, -1);
			break;
		case HapticTypes.Failure:
			AndroidVibrate(_failurePattern, _failurePatternAmplitude, -1);
			break;
		case HapticTypes.LightImpact:
			AndroidVibrate(LightDuration, LightAmplitude);
			break;
		case HapticTypes.MediumImpact:
			AndroidVibrate(MediumDuration, MediumAmplitude);
			break;
		case HapticTypes.HeavyImpact:
			AndroidVibrate(HeavyDuration, HeavyAmplitude);
			break;
		}
	}

	public static void AndroidVibrate(long milliseconds)
	{
		if (AndroidVibrator != null)
		{
			AndroidVibrator.Call("vibrate", milliseconds);
		}
	}

	public static void AndroidVibrate(long milliseconds, int amplitude)
	{
		if (AndroidSDKVersion() <= 25)
		{
			AndroidVibrate(milliseconds);
			return;
		}
		VibrationEffectClassInitialization();
		if (VibrationEffectClass == null)
		{
			AndroidVibrate(milliseconds);
			return;
		}
		VibrationEffect = VibrationEffectClass.CallStatic<AndroidJavaObject>("createOneShot", new object[2] { milliseconds, amplitude });
		if (VibrationEffect == null)
		{
			AndroidVibrate(milliseconds);
			return;
		}
		if (AndroidVibrator != null)
		{
			AndroidVibrator.Call("vibrate", VibrationEffect);
		}
	}

	public static void AndroidVibrate(long[] pattern, int repeat)
	{
		if (AndroidSDKVersion() <= 25)
		{
			if (AndroidVibrator != null)
			{
				AndroidVibrator.Call("vibrate", pattern, repeat);
			}
			return;
		}
		VibrationEffectClassInitialization();
		if (VibrationEffectClass == null)
		{
			return;
		}
		VibrationEffect = VibrationEffectClass.CallStatic<AndroidJavaObject>("createWaveform", new object[2] { pattern, repeat });
		if (VibrationEffect == null)
		{
			return;
		}
		if (AndroidVibrator != null)
		{
			AndroidVibrator.Call("vibrate", VibrationEffect);
		}
	}

	public static void AndroidVibrate(long[] pattern, int[] amplitudes, int repeat)
	{
		if (AndroidSDKVersion() <= 25)
		{
			if (AndroidVibrator != null)
			{
				AndroidVibrator.Call("vibrate", pattern, repeat);
			}
			return;
		}
		VibrationEffectClassInitialization();
		if (VibrationEffectClass == null)
		{
			return;
		}
		VibrationEffect = VibrationEffectClass.CallStatic<AndroidJavaObject>("createWaveform", new object[3] { pattern, amplitudes, repeat });
		if (VibrationEffect == null)
		{
			return;
		}
		if (AndroidVibrator != null)
		{
			AndroidVibrator.Call("vibrate", VibrationEffect);
		}
	}

	public static void AndroidCancelVibrations()
	{
		if (AndroidVibrator != null)
		{
			AndroidVibrator.Call("cancel");
		}
	}

	private static void VibrationEffectClassInitialization()
	{
		if (VibrationEffectClass == null)
		{
			VibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
		}
	}

	public static int AndroidSDKVersion()
	{
		if (_sdkVersion == -1)
		{
			string os = SystemInfo.operatingSystem ?? string.Empty;
			int dashIdx = os.IndexOf('-');
			if (dashIdx >= 0 && dashIdx + 1 < os.Length)
			{
				int len = Math.Min(3, os.Length - (dashIdx + 1));
				string sub = os.Substring(dashIdx + 1, len).Trim();
				if (!int.TryParse(sub, out _sdkVersion))
				{
					_sdkVersion = 0;
				}
			}
			else
			{
				_sdkVersion = 0;
			}
		}
		return _sdkVersion;
	}

	public AndroidTaptic()
	{
	}

	static AndroidTaptic()
	{
		LightDuration = 20L;
		MediumDuration = 40L;
		HeavyDuration = 80L;
		LightAmplitude = 40;
		MediumAmplitude = 120;
		HeavyAmplitude = 255;
		_sdkVersion = -1;
		_successPattern = new long[4] { 0L, 20L, 20L, 80L };
		_successPatternAmplitude = new int[4] { 0, 40, 0, 255 };
		_warningPattern = new long[4] { 0L, 80L, 20L, 40L };
		_warningPatternAmplitude = new int[4] { 0, 255, 0, 120 };
		_failurePattern = new long[8] { 0L, 40L, 20L, 40L, 20L, 80L, 20L, 20L };
		_failurePatternAmplitude = new int[8] { 0, 120, 0, 120, 0, 255, 0, 40 };
		if (Application.platform == RuntimePlatform.Android && !Application.isEditor)
		{
			UnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			CurrentActivity = UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
			if (CurrentActivity != null)
			{
				AndroidVibrator = CurrentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
			}
		}
	}
}
