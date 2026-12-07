using Rewired;
using System;using LSTools;using UnityEngine;
public static class InputManager
{
	public const string ACT_LSTICK_HOR = "act_LStickHor";

	public const string ACT_LSTICK_VER = "act_LStickVer";

	public const string ACT_A = "act_A";

	public const string ACT_B = "act_B";

	public const string ACT_X = "act_X";

	public const string ACT_Y = "act_Y";

	public const string ACT_LB = "act_LB";

	public const string ACT_RB = "act_RB";

	public const string ACT_START = "act_Start";

	public const string ACT_SELECT = "act_Select";

	public const string ACT_SETTINGS = "act_Settings";

	public const string ACT_LEFT = "act_Left";

	public const string ACT_RIGHT = "act_Right";

	public const string ACT_UP = "act_Up";

	public const string ACT_DOWN = "act_Down";

	public const string ACT_UI_HOR = "act_UIHor";

	public const string ACT_UI_LEFT = "act_UILeft";

	public const string ACT_UI_RIGHT = "act_UIRight";

	public const string ACT_UI_VER = "act_UIVer";

	public const string ACT_UI_UP = "act_UIUp";

	public const string ACT_UI_DOWN = "act_UIDown";

	public const string ACT_UNDO = "act_Undo";

	public const string ACT_RESTART = "act_Restart";

	public const string KEY_1 = "key_1";

	public const string KEY_2 = "key_2";

	public const string KEY_3 = "key_3";

	public const string KEY_4 = "key_4";

	public const string DEBUG_PREVLEVEL = "debug_PrevLevel";

	public const string DEBUG_NEXTLEVEL = "debug_NextLevel";

	public const string MOUSE_SCROLL = "mouse_Scroll";

	public const float MOUSE_SCROLL_SPEED = 50f;

	public const float STICK_DEADZONE = 0.1f;

	private const float INPUT_REPEAT_DELAY = 0.2f;

	private static float m_InputTime = -1f;

	private static float m_LastDir;

	public static Player GetRewiredPlayer()
	{
		return ReInput.players.GetPlayer(0);
	}

	public static ControllerType GetLastActiveControllerType()
	{
		return ReInput.controllers.GetLastActiveControllerType();
	}

	public static int GetTouchCount()
	{
		return ReInput.touch.touchCount;
	}

	public static bool GetUILeftDirInput()
	{
		return GetUIDirInput(ACT_UI_LEFT, -1f);
	}

	public static bool GetUIRightDirInput()
	{
		return GetUIDirInput(ACT_UI_RIGHT, 1f);
	}

	private static bool GetUIDirInput(string kbmAction, float dir)
	{
		Player rewiredPlayer = GetRewiredPlayer();
		if (rewiredPlayer == null)
		{
			return false;
		}
		if (rewiredPlayer.GetButtonRepeating(kbmAction))
		{
			m_InputTime = Time.unscaledTime;
			m_LastDir = dir;
			return true;
		}
		if (m_LastDir == dir && Time.unscaledTime - m_InputTime < INPUT_REPEAT_DELAY)
		{
			return false;
		}
		float axisRaw = rewiredPlayer.GetAxisRaw(ACT_UI_HOR);
		if (Mathf.Abs(axisRaw) > STICK_DEADZONE)
		{
			float num = ((axisRaw >= 0f) ? 1f : (-1f));
			if (num == dir)
			{
				m_InputTime = Time.unscaledTime;
				m_LastDir = dir;
				return true;
			}
		}
		return false;
	}

	public static EDirection GetLStickDirection()
	{
		Player rewiredPlayer = GetRewiredPlayer();
		if (rewiredPlayer == null)
		{
			return EDirection.None;
		}
		float axis = rewiredPlayer.GetAxis(ACT_LSTICK_HOR);
		float axis2 = rewiredPlayer.GetAxis(ACT_LSTICK_VER);
		if (Mathf.Abs(axis) > STICK_DEADZONE || Mathf.Abs(axis2) > STICK_DEADZONE)
		{
			if (axis > 0f)
			{
				return (axis2 < 0f) ? EDirection.SE : EDirection.NE;
			}
			return (axis2 < 0f) ? EDirection.SW : EDirection.NW;
		}
		return EDirection.None;
	}
}
