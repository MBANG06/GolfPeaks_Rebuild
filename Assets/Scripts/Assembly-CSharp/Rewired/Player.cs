using System.Collections.Generic;
using UnityEngine;

namespace Rewired
{
	public class Player
	{
		private enum ButtonQueryMode
		{
			Held,
			Down,
			Up
		}

		private const float RepeatInitialDelay = 0.4f;

		private const float RepeatRate = 0.12f;

		private static readonly Dictionary<string, KeyCode[]> s_ButtonBindings = new Dictionary<string, KeyCode[]>
		{
			{ "act_A", new[] { KeyCode.Return, KeyCode.Space, KeyCode.KeypadEnter } },
			{ "act_B", new[] { KeyCode.Backspace } },
			{ "act_Start", new[] { KeyCode.Escape } },
			{ "UICancel", new[] { KeyCode.Escape, KeyCode.Backspace } },
			{ "act_Restart", new[] { KeyCode.R } },
			{ "act_Undo", new[] { KeyCode.Z } },
			{ "act_Settings", new[] { KeyCode.Tab, KeyCode.O } },
			{ "act_Select", new[] { KeyCode.BackQuote } },
			{ "act_LB", new[] { KeyCode.Q, KeyCode.PageUp } },
			{ "act_RB", new[] { KeyCode.E, KeyCode.PageDown } },
			{ "act_Up", new[] { KeyCode.W, KeyCode.UpArrow } },
			{ "act_Down", new[] { KeyCode.S, KeyCode.DownArrow } },
			{ "act_Left", new[] { KeyCode.A, KeyCode.LeftArrow } },
			{ "act_Right", new[] { KeyCode.D, KeyCode.RightArrow } },
			{ "act_UIUp", new[] { KeyCode.W, KeyCode.UpArrow } },
			{ "act_UIDown", new[] { KeyCode.S, KeyCode.DownArrow } },
			{ "act_UILeft", new[] { KeyCode.A, KeyCode.LeftArrow } },
			{ "act_UIRight", new[] { KeyCode.D, KeyCode.RightArrow } },
			{ "act_X", new[] { KeyCode.X } },
			{ "act_Y", new[] { KeyCode.Y } },
			{ "key_1", new[] { KeyCode.Alpha1 } },
			{ "key_2", new[] { KeyCode.Alpha2 } },
			{ "key_3", new[] { KeyCode.Alpha3 } },
			{ "key_4", new[] { KeyCode.Alpha4 } }
		};

		private readonly Dictionary<string, float> m_NextRepeatTimes = new Dictionary<string, float>();

		public int id { get; internal set; }

		public string name { get; internal set; }

		public Player(int id)
		{
			this.id = id;
			name = "Player" + id;
		}

		public bool GetButton(string actionName)
		{
			return QueryButton(actionName, ButtonQueryMode.Held);
		}

		public bool GetButtonDown(string actionName)
		{
			return QueryButton(actionName, ButtonQueryMode.Down);
		}

		public bool GetButtonUp(string actionName)
		{
			return QueryButton(actionName, ButtonQueryMode.Up);
		}

		public bool GetButtonRepeating(string actionName)
		{
			if (string.IsNullOrEmpty(actionName))
			{
				return false;
			}
			float now = Time.unscaledTime;
			if (GetButtonDown(actionName))
			{
				m_NextRepeatTimes[actionName] = now + RepeatInitialDelay;
				return true;
			}
			if (!GetButton(actionName))
			{
				m_NextRepeatTimes.Remove(actionName);
				return false;
			}
			float nextTime;
			if (!m_NextRepeatTimes.TryGetValue(actionName, out nextTime))
			{
				m_NextRepeatTimes[actionName] = now + RepeatInitialDelay;
				return false;
			}
			if (now >= nextTime)
			{
				m_NextRepeatTimes[actionName] = now + RepeatRate;
				return true;
			}
			return false;
		}

		public bool GetAnyButton()
		{
			return Input.anyKey;
		}

		public bool GetAnyButtonDown()
		{
			return Input.anyKeyDown;
		}

		public float GetAxis(string actionName)
		{
			return QueryAxis(actionName);
		}

		public float GetAxisRaw(string actionName)
		{
			return QueryAxis(actionName);
		}

		private static bool QueryButton(string actionName, ButtonQueryMode mode)
		{
			if (string.IsNullOrEmpty(actionName))
			{
				return false;
			}
			KeyCode[] keys;
			if (!s_ButtonBindings.TryGetValue(actionName, out keys))
			{
				return false;
			}
			for (int i = 0; i < keys.Length; i++)
			{
				KeyCode key = keys[i];
				bool matched;
				switch (mode)
				{
				case ButtonQueryMode.Held:
					matched = Input.GetKey(key);
					break;
				case ButtonQueryMode.Down:
					matched = Input.GetKeyDown(key);
					break;
				default:
					matched = Input.GetKeyUp(key);
					break;
				}
				if (matched)
				{
					return true;
				}
			}
			return false;
		}

		private static float QueryAxis(string actionName)
		{
			switch (actionName)
			{
			case "act_UIHor":
			case "act_LStickHor":
				return GetDigitalAxis(KeyCode.A, KeyCode.LeftArrow, KeyCode.D, KeyCode.RightArrow);
			case "act_UIVer":
			case "act_LStickVer":
				return GetDigitalAxis(KeyCode.S, KeyCode.DownArrow, KeyCode.W, KeyCode.UpArrow);
			case "mouse_Scroll":
				return Input.mouseScrollDelta.y;
			default:
				return 0f;
			}
		}

		private static float GetDigitalAxis(KeyCode neg1, KeyCode neg2, KeyCode pos1, KeyCode pos2)
		{
			float value = 0f;
			if (Input.GetKey(neg1) || Input.GetKey(neg2))
			{
				value -= 1f;
			}
			if (Input.GetKey(pos1) || Input.GetKey(pos2))
			{
				value += 1f;
			}
			return value;
		}
	}
}
