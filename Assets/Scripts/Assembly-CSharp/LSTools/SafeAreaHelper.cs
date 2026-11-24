using UnityEngine;

namespace LSTools
{
	public class SafeAreaHelper : MonoBehaviour
	{
		private Rect lastSafeArea;

		private RectTransform parentRectTransform;

		private void Start()
		{
			parentRectTransform = GetComponentInParent<RectTransform>();
		}

		private void Update()
		{
			if (lastSafeArea != Screen.safeArea)
			{
				ApplySafeArea();
			}
		}

		private void ApplySafeArea()
		{
			Rect safeArea = Screen.safeArea;
			float scaleRatio = parentRectTransform.rect.width / (float)Screen.width;
			float rightInset = (float)Screen.width - safeArea.xMax;
			float topInset = (float)Screen.height - safeArea.yMax;
			RectTransform rectTransform = GetComponent<RectTransform>();
			rectTransform.offsetMin = new Vector2(safeArea.x * scaleRatio, safeArea.y * scaleRatio);
			rectTransform.offsetMax = new Vector2(-rightInset * scaleRatio, -topInset * scaleRatio);
			lastSafeArea = Screen.safeArea;
		}
	}
}
