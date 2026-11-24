using UnityEngine;

public class Taptic : MonoBehaviour
{
	public static bool tapticOn;

	public static void Warning()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		AndroidTaptic.Haptic(HapticTypes.Warning);
	}

	public static void Failure()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		AndroidTaptic.Haptic(HapticTypes.Failure);
	}

	public static void Success()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		AndroidTaptic.Haptic(HapticTypes.Success);
	}

	public static void Light()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		AndroidTaptic.Haptic(HapticTypes.LightImpact);
	}

	public static void Medium()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		AndroidTaptic.Haptic(HapticTypes.MediumImpact);
	}

	public static void Heavy()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		AndroidTaptic.Haptic(HapticTypes.HeavyImpact);
	}

	public static void Default()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		Handheld.Vibrate();
	}

	public static void Vibrate()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		AndroidTaptic.Vibrate();
	}

	public static void Selection()
	{
		if (!tapticOn || Application.isEditor)
		{
			return;
		}
		AndroidTaptic.Haptic(HapticTypes.Selection);
	}

	private static bool iPhone6s()
	{
		return SystemInfo.deviceModel == "iPhone8,1" || SystemInfo.deviceModel == "iPhone8,2";
	}

	public Taptic()
	{
	}

	static Taptic()
	{
		tapticOn = true;
	}
}
