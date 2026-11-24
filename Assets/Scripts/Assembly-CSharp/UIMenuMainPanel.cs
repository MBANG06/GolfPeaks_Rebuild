using LSTools;
using UnityEngine;
public class UIMenuMainPanel : AUIPanel
{
	public void ResizeAfterReparenting()
	{
		RectTransform rectTransform = Transform as RectTransform;
		if (rectTransform != null)
		{
			rectTransform.localPosition = Vector3.zero;
			rectTransform.sizeDelta = Vector2.zero;
		}
	}
}
