using LSTools;
using Rewired;
using UnityEngine;
using System;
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
	}

	private void OnDestroy()
	{
	}

	private void HandleInputSourceChanged(Controller controller)
	{
	}
}
