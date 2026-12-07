using System.Collections.Generic;

namespace Rewired
{
	public delegate void ActiveControllerChangedDelegate(Controller controller);

	public static class ReInput
	{
		private static readonly PlayerHelper s_Players = new PlayerHelper();

		private static readonly ControllerHelper s_Controllers = new ControllerHelper();

		private static readonly MappingHelper s_Mapping = new MappingHelper();

		private static readonly UnityTouch s_Touch = new UnityTouch();

		public static PlayerHelper players
		{
			get
			{
				return s_Players;
			}
		}

		public static ControllerHelper controllers
		{
			get
			{
				return s_Controllers;
			}
		}

		public static MappingHelper mapping
		{
			get
			{
				return s_Mapping;
			}
		}

		public static UnityTouch touch
		{
			get
			{
				return s_Touch;
			}
		}

		public static bool isReady
		{
			get
			{
				return true;
			}
		}

		public static bool initialized
		{
			get
			{
				return true;
			}
		}

		public sealed class PlayerHelper
		{
			private readonly List<Player> m_Players = new List<Player>();

			public PlayerHelper()
			{
				m_Players.Add(new Player(0));
			}

			public IList<Player> Players
			{
				get
				{
					return m_Players;
				}
			}

			public int playerCount
			{
				get
				{
					return m_Players.Count;
				}
			}

			public Player GetPlayer(int playerId)
			{
				if (playerId < 0 || playerId >= m_Players.Count)
				{
					return null;
				}
				return m_Players[playerId];
			}

			public Player GetPlayer(string playerName)
			{
				return m_Players[0];
			}

			public Player GetSystemPlayer()
			{
				return m_Players[0];
			}
		}

		public sealed class ControllerHelper
		{
			private readonly Controller m_Keyboard = new Controller(ControllerType.Keyboard, 0);

			private readonly Controller m_Mouse = new Controller(ControllerType.Mouse, 1);

			private readonly Controller m_Custom = new Controller(ControllerType.Custom, 2);

			private ControllerType m_LastActiveControllerType = ControllerType.Mouse;

			private UnityEngine.Vector3 m_LastMousePosition;

			private bool m_HasMousePosition;

			private readonly List<ActiveControllerChangedDelegate> m_LastActiveControllerChanged = new List<ActiveControllerChangedDelegate>();

			private bool m_NotifyingActiveControllerChanged;

			public ControllerType GetLastActiveControllerType()
			{
				ControllerType controllerType = m_LastActiveControllerType;
				UnityEngine.Vector3 mousePosition = UnityEngine.Input.mousePosition;
				bool mouseMoved = m_HasMousePosition && (mousePosition - m_LastMousePosition).sqrMagnitude > 1f;
				m_LastMousePosition = mousePosition;
				m_HasMousePosition = true;
				if (UnityEngine.Input.touchCount > 0)
				{
					controllerType = ControllerType.Custom;
				}
				else if (UnityEngine.Input.mousePresent && (mouseMoved || UnityEngine.Input.GetMouseButton(0) || UnityEngine.Input.GetMouseButton(1) || UnityEngine.Input.GetMouseButton(2) || UnityEngine.Input.mouseScrollDelta.sqrMagnitude > 0f))
				{
					controllerType = ControllerType.Mouse;
				}
				else if (UnityEngine.Input.anyKey)
				{
					controllerType = ControllerType.Keyboard;
				}
				if (controllerType != m_LastActiveControllerType)
				{
					m_LastActiveControllerType = controllerType;
					NotifyActiveControllerChanged();
				}
				return m_LastActiveControllerType;
			}

			public void AddLastActiveControllerChangedDelegate(ActiveControllerChangedDelegate callback)
			{
				if (callback != null && !m_LastActiveControllerChanged.Contains(callback))
				{
					m_LastActiveControllerChanged.Add(callback);
				}
			}

			public void RemoveLastActiveControllerChangedDelegate(ActiveControllerChangedDelegate callback)
			{
				if (callback != null)
				{
					m_LastActiveControllerChanged.Remove(callback);
				}
			}

			private void NotifyActiveControllerChanged()
			{
				if (m_NotifyingActiveControllerChanged)
				{
					return;
				}
				m_NotifyingActiveControllerChanged = true;
				Controller controller = GetLastActiveController();
				ActiveControllerChangedDelegate[] snapshot = m_LastActiveControllerChanged.ToArray();
				for (int i = 0; i < snapshot.Length; i++)
				{
					snapshot[i]?.Invoke(controller);
				}
				m_NotifyingActiveControllerChanged = false;
			}

			public Controller GetLastActiveController()
			{
				switch (GetLastActiveControllerType())
				{
				case ControllerType.Mouse:
					return m_Mouse;
				case ControllerType.Custom:
					return m_Custom;
				default:
					return m_Keyboard;
				}
			}

			public Controller GetController(ControllerType controllerType)
			{
				if (controllerType == ControllerType.Mouse)
				{
					return m_Mouse;
				}
				if (controllerType == ControllerType.Keyboard)
				{
					return m_Keyboard;
				}
				if (controllerType == ControllerType.Custom)
				{
					return m_Custom;
				}
				return null;
			}

			public int joystickCount
			{
				get
				{
					return 0;
				}
			}

			public Joystick GetJoystick(int joystickId)
			{
				return null;
			}
		}

		public sealed class MappingHelper
		{
			public int GetActionId(string actionName)
			{
				return -1;
			}
		}

		public sealed class UnityTouch
		{
			public int touchCount
			{
				get
				{
					return UnityEngine.Input.touchCount;
				}
			}

			public UnityEngine.Touch GetTouch(int index)
			{
				return UnityEngine.Input.GetTouch(index);
			}
		}
	}
}
