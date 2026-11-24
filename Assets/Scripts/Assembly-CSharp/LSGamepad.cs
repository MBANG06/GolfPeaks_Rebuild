using UnityEngine;

public class LSGamepad : MonoBehaviour
{
	private static LSGamepad m_Instance;

	public static float leftStickDelta;

	private static float prevAngle;

	private static string defHorizontalAxis = "HorizontalGP";

	private static string defVerticalAxis = "VerticalGP";

	private static void CreateSingleton()
	{
		if (m_Instance == null)
		{
			GameObject gameObject = new GameObject("LSGamepad");
			m_Instance = gameObject.AddComponent<LSGamepad>();
			Object.DontDestroyOnLoad(gameObject);
			gameObject.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
			m_Instance.Initialize();
		}
	}

	private void Initialize()
	{
		prevAngle = GetStickAngle();
	}

	private void LateUpdate()
	{
		CalculateStickDelta();
		LSDebug.WriteLine("Stick Angle", GetStickAngle().ToString());
	}

	public static float GetStickAngle()
	{
		return Mathf.Atan2(Input.GetAxisRaw(defHorizontalAxis), Input.GetAxisRaw(defVerticalAxis)) * Mathf.Rad2Deg;
	}

	public static float GetStickAngle(float axisHorizontal, float axisVertical)
	{
		return Mathf.Atan2(axisHorizontal, axisVertical) * Mathf.Rad2Deg;
	}

	public static bool GetStickAngleDZ(float deadZone, ref float angle)
	{
		float axisRaw = Input.GetAxisRaw(defHorizontalAxis);
		float axisRaw2 = Input.GetAxisRaw(defVerticalAxis);
		bool flag = Mathf.Abs(axisRaw) >= deadZone || Mathf.Abs(axisRaw2) >= deadZone;
		if (flag)
		{
			angle = Mathf.Atan2(axisRaw, axisRaw2) * Mathf.Rad2Deg;
		}
		return flag;
	}

	private void CalculateStickDelta()
	{
		float angle = 0f;
		GetStickAngleDZ(0.1f, ref angle);
		if (Mathf.Abs(angle) > 90f && Mathf.Sign(angle) != Mathf.Sign(prevAngle))
		{
			prevAngle -= Mathf.Sign(prevAngle) * 360f;
		}
		leftStickDelta = angle - prevAngle;
		LSDebug.WriteLine("Delta", leftStickDelta.ToString());
		prevAngle = angle;
	}
}