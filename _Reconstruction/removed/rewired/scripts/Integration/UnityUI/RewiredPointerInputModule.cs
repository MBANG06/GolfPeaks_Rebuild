using System.Collections.Generic;
using Rewired.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using System;using System.Runtime.CompilerServices;using System.Text;using Rewired.Utils;
namespace Rewired.Integration.UnityUI
{
	public abstract class RewiredPointerInputModule : BaseInputModule
	{
		protected class MouseState
		{
			private List<ButtonState> m_TrackedButtons;

			public bool AnyPressesThisFrame()
			{
				return false;
			}

			public bool AnyReleasesThisFrame()
			{
				return false;
			}

			public ButtonState GetButtonState(int button)
			{
				return null;
			}

			public void SetButtonState(int button, PointerEventData.FramePressState stateForMouseButton, PlayerPointerEventData data)
			{
			}
		}

		public class MouseButtonEventData
		{
			public PointerEventData.FramePressState buttonState;

			public PlayerPointerEventData buttonData;

			public bool PressedThisFrame()
			{
				//IL_0014: Expected Obj, but got I8
				object obj = (long)buttonState & 0xFFFFFFFDL;
				return obj == null;
			}

			public bool ReleasedThisFrame()
			{
				return false;
			}
		}

		protected class ButtonState
		{
			private int m_Button;

			private MouseButtonEventData m_EventData;

			public MouseButtonEventData eventData
{				get
				{
					return m_EventData;
				}
				set
				{
					m_EventData = value;
				}
}
			public int button
{				get
				{
					return m_Button;
				}
				set
				{
					m_Button = value;
				}
}		}

		private sealed class UnityInputSource : IMouseInputSource, ITouchInputSource
		{
			private Vector2 m_MousePosition;

			private Vector2 m_MousePositionPrev;

			private int m_LastUpdatedFrame= -1;

			int IMouseInputSource.playerId 			{
				get
				{
					TryUpdate();
					return 0;
				}
			}

			int ITouchInputSource.playerId 			{
				get
				{
					TryUpdate();
					return 0;
				}
			}

			bool IMouseInputSource.enabled 			{
				get
				{
					TryUpdate();
					return Input.mousePresent;
				}
			}

			bool IMouseInputSource.locked 			{
				get
				{
					//IL_0022: Expected Obj, but got I4
					TryUpdate();
					CursorLockMode lockState = Cursor.lockState;
					object obj = lockState - 1;
					return obj == null;
				}
			}

			int IMouseInputSource.buttonCount 			{
				get
				{
					TryUpdate();
					return 3;
				}
			}

			Vector2 IMouseInputSource.screenPosition 			{
				get
				{
					TryUpdate();
					return Input.mousePosition;
				}
			}

			Vector2 IMouseInputSource.screenPositionDelta 			=> default;
			Vector2 IMouseInputSource.wheelDelta 			{
				get
				{
					TryUpdate();
					return Input.mouseScrollDelta;
				}
			}

			bool ITouchInputSource.touchSupported 			{
				get
				{
					TryUpdate();
					return Input.touchSupported;
				}
			}

			int ITouchInputSource.touchCount 			{
				get
				{
					TryUpdate();
					return Input.touchCount;
				}
			}

			bool IMouseInputSource.GetButtonDown(int button)
			{
				TryUpdate();
				return Input.GetMouseButtonDown(button);
			}

			bool IMouseInputSource.GetButtonUp(int button)
			{
				TryUpdate();
				return Input.GetMouseButtonUp(button);
			}

			bool IMouseInputSource.GetButton(int button)
			{
				TryUpdate();
				return Input.GetMouseButton(button);
			}

			Touch ITouchInputSource.GetTouch(int index)
			{
				return default;
			}

			private void TryUpdate()
			{
				int frameCount = Time.frameCount;
				if (frameCount != m_LastUpdatedFrame)
				{
					int frameCount2 = Time.frameCount;
					m_LastUpdatedFrame = frameCount2;
					m_MousePositionPrev = m_MousePosition;
					Vector3 mousePosition = Input.mousePosition;
					Vector2 mousePosition2 = default;
					m_MousePosition = mousePosition2;
				}
			}
		}

		public const int kMouseLeftId = -1;

		public const int kMouseRightId = -2;

		public const int kMouseMiddleId = -3;

		public const int kFakeTouchesId = -4;

		private const int customButtonsStartingId = -2147483520;

		private const int customButtonsMaxCount = 128;

		private const int customButtonsLastId = -2147483392;

		private readonly List<IMouseInputSource> m_MouseInputSourcesList;

		private Dictionary<int, Dictionary<int, PlayerPointerEventData>[]> m_PlayerPointerData;

		private ITouchInputSource m_UserDefaultTouchInputSource;

		private UnityInputSource __m_DefaultInputSource;

		private readonly MouseState m_MouseState;

		private UnityInputSource defaultInputSource => null;

		private IMouseInputSource defaultMouseInputSource 		{
			get
			{
				return defaultInputSource;
			}
		}

		protected ITouchInputSource defaultTouchInputSource 		{
			get
			{
				return defaultInputSource;
			}
		}

		protected virtual bool isMouseSupported => false;

		protected bool IsDefaultMouse(IMouseInputSource mouse)
		{
			return false;
		}

		public IMouseInputSource GetMouseInputSource(int playerId, int mouseIndex)
		{
			return null;
		}

		public void RemoveMouseInputSource(IMouseInputSource source)
		{
		}

		public void AddMouseInputSource(IMouseInputSource source)
		{
		}

		public int GetMouseInputSourceCount(int playerId)
		{
			return 0;
		}

		public ITouchInputSource GetTouchInputSource(int playerId, int sourceIndex)
		{
			return null;
		}

		public void RemoveTouchInputSource(ITouchInputSource source)
		{
		}

		public void AddTouchInputSource(ITouchInputSource source)
		{
		}

		public int GetTouchInputSourceCount(int playerId)
		{
			return IsDefaultPlayer(playerId) ? 1 : 0;
		}

		protected void ClearMouseInputSources()
		{
		}

		protected abstract bool IsDefaultPlayer(int playerId);

		protected bool GetPointerData(int playerId, int pointerIndex, int pointerTypeId, out PlayerPointerEventData data, bool create, PointerEventType pointerEventType)
		{
			data = null;
			return false;
		}

		private PlayerPointerEventData CreatePointerEventData(int playerId, int pointerIndex, int pointerTypeId, PointerEventType pointerEventType)
		{
			return null;
		}

		protected void RemovePointerData(PlayerPointerEventData data)
		{
		}

		protected PlayerPointerEventData GetTouchPointerEventData(int playerId, int touchDeviceIndex, Touch input, out bool pressed, out bool released)
		{
			pressed = default;
			released = default;
			return null;
		}

		protected virtual MouseState GetMousePointerEventData(int playerId, int mouseIndex)
		{
			return null;
		}

		protected PlayerPointerEventData GetLastPointerEventData(int playerId, int pointerIndex, int pointerTypeId, bool ignorePointerTypeId, PointerEventType pointerEventType)
		{
			return null;
		}

		private static bool ShouldStartDrag(Vector2 pressPos, Vector2 currentPos, float threshold, bool useDragThreshold)
		{
			return false;
		}

		protected virtual void ProcessMove(PlayerPointerEventData pointerEvent)
		{
		}

		protected virtual void ProcessDrag(PlayerPointerEventData pointerEvent)
		{
		}

		public override bool IsPointerOverGameObject(int pointerTypeId)
		{
			return false;
		}

		protected void ClearSelection()
		{
		}

		public override string ToString()
		{
			return null;
		}

		protected void DeselectIfSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
		{
		}

		protected void CopyFromTo(PointerEventData from, PointerEventData to)
		{
		}

		protected PointerEventData.FramePressState StateForMouseButton(int playerId, int mouseIndex, int buttonId)
		{
			return PointerEventData.FramePressState.Pressed;
		}
	}
}
