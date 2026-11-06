using UnityEngine;

public class LSGamepad : MonoBehaviour
{
	private static LSGamepad m_Instance;

	public static float leftStickDelta;

	private static float prevAngle;

	private static string defHorizontalAxis;

	private static string defVerticalAxis;

	private static void CreateSingleton()
	{
	}

	private void Initialize()
	{
	}

	private void LateUpdate()
	{
	}

	public static float GetStickAngle()
	{
		return 0f;
	}

	public static float GetStickAngle(float axisHorizontal, float axisVertical)
	{
		return 0f;
	}

	public static bool GetStickAngleDZ(float deadZone, ref float angle)
	{
		return false;
	}

	private void CalculateStickDelta()
	{
	}
}
