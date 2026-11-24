using LSTools;
using Rewired;
using UnityEngine;

public class UIInputView : AUIBehaviour
{
	[SerializeField]
	private GameObject m_KeyboardMouseDir;

	[SerializeField]
	private GameObject m_GamepadDir;

	[SerializeField]
	private GameObject m_KeyboardButton;

	private void Start()
	{
		ReInput.ControllerHelper controllers = ReInput.controllers;
		if (controllers != null)
		{
			controllers.AddLastActiveControllerChangedDelegate(HandleInputSourceChanged);
			HandleInputSourceChanged(controllers.GetLastActiveController());
		}
	}

	private void OnDestroy()
	{
		if (ReInput.isReady)
		{
			ReInput.ControllerHelper controllers = ReInput.controllers;
			if (controllers != null)
			{
				controllers.RemoveLastActiveControllerChangedDelegate(HandleInputSourceChanged);
			}
		}
	}

	private void HandleInputSourceChanged(Controller controller)
	{
		if (controller == null)
		{
			return;
		}
		bool flag = controller.type == ControllerType.Joystick || (GolfManager.Instance.Platform != null && GolfManager.Instance.Platform.IsSteamDeck);
		if (m_KeyboardMouseDir != null)
		{
			m_KeyboardMouseDir.SetActive(!flag);
		}
		if (m_GamepadDir != null)
		{
			m_GamepadDir.SetActive(flag);
		}
		if (m_KeyboardButton != null)
		{
			m_KeyboardButton.SetActive(value: false);
		}
	}
}
