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

	private static float m_InputTime;

	private static float m_LastDir;

	public static Player GetRewiredPlayer()
	{
		ReInput.PlayerHelper players = ReInput.players;
		if (players != null)
		{
			return players.GetPlayer(0);
		}
		return (Player)(object)new NullReferenceException();
	}

	public static ControllerType GetLastActiveControllerType()
	{
		return ControllerType.Keyboard;
	}

	public static int GetTouchCount()
	{
		return 0;
	}

	public static bool GetUILeftDirInput()
	{
		return false;
	}

	public static bool GetUIRightDirInput()
	{
		return false;
	}

	private static bool GetUIDirInput(string kbmAction, float dir)
	{
		return false;
	}

	public static EDirection GetLStickDirection()
	{
		return EDirection.NW;
	}
}
