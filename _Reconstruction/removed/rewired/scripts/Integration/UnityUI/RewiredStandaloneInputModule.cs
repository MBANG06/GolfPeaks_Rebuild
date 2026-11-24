using System;
using System.Collections.Generic;
using Rewired.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using System.Runtime.CompilerServices;using Rewired.UI;using Rewired.Utils;
namespace Rewired.Integration.UnityUI
{
	[AddComponentMenu("Rewired/Rewired Standalone Input Module")]
	public sealed class RewiredStandaloneInputModule : RewiredPointerInputModule
	{
		[Serializable]
		public class PlayerSetting
		{
			public int playerId;

			public List<Rewired.Components.PlayerMouse> playerMice;

			public PlayerSetting()
			{
			}

			private PlayerSetting(PlayerSetting other)
			{
			}

			public PlayerSetting Clone()
			{
				return null;
			}
		}

		private const string DEFAULT_ACTION_MOVE_HORIZONTAL = "UIHorizontal";

		private const string DEFAULT_ACTION_MOVE_VERTICAL = "UIVertical";

		private const string DEFAULT_ACTION_SUBMIT = "UISubmit";

		private const string DEFAULT_ACTION_CANCEL = "UICancel";

		[SerializeField]
		[Tooltip("(Optional) Link the Rewired Input Manager here for easier access to Player ids, etc.")]
		private InputManager_Base rewiredInputManager;

		[Tooltip("Use all Rewired game Players to control the UI. This does not include the System Player. If enabled, this setting overrides individual Player Ids set in Rewired Player Ids.")]
		[SerializeField]
		private bool useAllRewiredGamePlayers;

		[SerializeField]
		[Tooltip("Allow the Rewired System Player to control the UI.")]
		private bool useRewiredSystemPlayer;

		[Tooltip("A list of Player Ids that are allowed to control the UI. If Use All Rewired Game Players = True, this list will be ignored.")]
		[SerializeField]
		private int[] rewiredPlayerIds;

		[SerializeField]
		[Tooltip("Allow only Players with Player.isPlaying = true to control the UI.")]
		private bool usePlayingPlayersOnly;

		[SerializeField]
		[Tooltip("Player Mice allowed to interact with the UI. Each Player that owns a Player Mouse must also be allowed to control the UI or the Player Mouse will not function.")]
		private List<Rewired.Components.PlayerMouse> playerMice;

		[SerializeField]
		[Tooltip("Makes an axis press always move only one UI selection. Enable if you do not want to allow scrolling through UI elements by holding an axis direction.")]
		private bool moveOneElementPerAxisPress;

		[Tooltip("If enabled, Action Ids will be used to set the Actions. If disabled, string names will be used to set the Actions.")]
		[SerializeField]
		private bool setActionsById;

		[Tooltip("Id of the horizontal Action for movement (if axis events are used).")]
		[SerializeField]
		private int horizontalActionId;

		[Tooltip("Id of the vertical Action for movement (if axis events are used).")]
		[SerializeField]
		private int verticalActionId;

		[SerializeField]
		[Tooltip("Id of the Action used to submit.")]
		private int submitActionId;

		[SerializeField]
		[Tooltip("Id of the Action used to cancel.")]
		private int cancelActionId;

		[Tooltip("Name of the horizontal axis for movement (if axis events are used).")]
		[SerializeField]
		private string m_HorizontalAxis;

		[SerializeField]
		[Tooltip("Name of the vertical axis for movement (if axis events are used).")]
		private string m_VerticalAxis;

		[SerializeField]
		[Tooltip("Name of the action used to submit.")]
		private string m_SubmitButton;

		[SerializeField]
		[Tooltip("Name of the action used to cancel.")]
		private string m_CancelButton;

		[Tooltip("Number of selection changes allowed per second when a movement button/axis is held in a direction.")]
		[SerializeField]
		private float m_InputActionsPerSecond;

		[SerializeField]
		[Tooltip("Delay in seconds before vertical/horizontal movement starts repeating continouously when a movement direction is held.")]
		private float m_RepeatDelay;

		[SerializeField]
		[Tooltip("Allows the mouse to be used to select elements.")]
		private bool m_allowMouseInput;

		[Tooltip("Allows the mouse to be used to select elements if the device also supports touch control.")]
		[SerializeField]
		private bool m_allowMouseInputIfTouchSupported;

		[Tooltip("Allows touch input to be used to select elements.")]
		[SerializeField]
		private bool m_allowTouchInput;

		[Tooltip("Deselects the current selection on mouse/touch click when the pointer is not over a selectable object.")]
		[SerializeField]
		private bool m_deselectIfBackgroundClicked;

		[SerializeField]
		[Tooltip("Deselects the current selection on mouse/touch click before selecting the next object.")]
		private bool m_deselectBeforeSelecting;

		[SerializeField]
		[Tooltip("Forces the module to always be active.")]
		[FormerlySerializedAs("m_AllowActivationOnMobileDevice")]
		private bool m_ForceModuleActive;

		[NonSerialized]
		private int[] playerIds;

		private bool recompiling;

		[NonSerialized]
		private bool isTouchSupported;

		[NonSerialized]
		private double m_PrevActionTime;

		[NonSerialized]
		private Vector2 m_LastMoveVector;

		[NonSerialized]
		private int m_ConsecutiveMoveCount;

		[NonSerialized]
		private bool m_HasFocus;

		public InputManager_Base RewiredInputManager
{			get
			{
				return rewiredInputManager;
			}
			set
			{
				rewiredInputManager = value;
			}
}
		public bool UseAllRewiredGamePlayers
{			get
			{
				return useAllRewiredGamePlayers;
			}
			set
			{
				useAllRewiredGamePlayers = value;
				if (useAllRewiredGamePlayers != value)
				{
					SetupRewiredVars();
				}
			}
}
		public bool UseRewiredSystemPlayer
{			get
			{
				return useRewiredSystemPlayer;
			}
			set
			{
				useRewiredSystemPlayer = value;
				if (useRewiredSystemPlayer != value)
				{
					SetupRewiredVars();
				}
			}
}
		public int[] RewiredPlayerIds
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool UsePlayingPlayersOnly
{			get
			{
				return usePlayingPlayersOnly;
			}
			set
			{
				usePlayingPlayersOnly = value;
			}
}
		public List<Rewired.Components.PlayerMouse> PlayerMice
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool MoveOneElementPerAxisPress
{			get
			{
				return moveOneElementPerAxisPress;
			}
			set
			{
				moveOneElementPerAxisPress = value;
			}
}
		public bool allowMouseInput
{			get
			{
				return m_allowMouseInput;
			}
			set
			{
				m_allowMouseInput = value;
			}
}
		public bool allowMouseInputIfTouchSupported
{			get
			{
				return m_allowMouseInputIfTouchSupported;
			}
			set
			{
				m_allowMouseInputIfTouchSupported = value;
			}
}
		public bool allowTouchInput
{			get
			{
				return m_allowTouchInput;
			}
			set
			{
				m_allowTouchInput = value;
			}
}
		public bool deselectIfBackgroundClicked
{			get
			{
				return m_deselectIfBackgroundClicked;
			}
			set
			{
				m_deselectIfBackgroundClicked = value;
			}
}
		private bool deselectBeforeSelecting
{			get
			{
				return m_deselectBeforeSelecting;
			}
			set
			{
				m_deselectBeforeSelecting = value;
			}
}
		public bool SetActionsById
{			get
			{
				return setActionsById;
			}
			set
			{
				if (setActionsById != value)
				{
					setActionsById = value;
					SetupRewiredVars();
				}
			}
}
		public int HorizontalActionId
{			get
			{
				return horizontalActionId;
			}
			set
			{
			}
}
		public int VerticalActionId
{			get
			{
				return verticalActionId;
			}
			set
			{
			}
}
		public int SubmitActionId
{			get
			{
				return submitActionId;
			}
			set
			{
			}
}
		public int CancelActionId
{			get
			{
				return cancelActionId;
			}
			set
			{
			}
}
		protected override bool isMouseSupported 		{
			get
			{
				if (base.isMouseSupported && ~(m_allowMouseInput ? 1u : 0u) == 0)
				{
					if (~(isTouchSupported ? 1u : 0u) == 0)
					{
						bool flag = !m_allowMouseInputIfTouchSupported;
						return !flag;
					}
					return true;
				}
				return false;
			}
		}

		private bool isTouchAllowed 		{
			get
			{
				return m_allowTouchInput;
			}
		}

		[Obsolete("allowActivationOnMobileDevice has been deprecated. Use forceModuleActive instead")]
		public bool allowActivationOnMobileDevice
{			get
			{
				return m_ForceModuleActive;
			}
			set
			{
				m_ForceModuleActive = value;
			}
}
		public bool forceModuleActive
{			get
			{
				return m_ForceModuleActive;
			}
			set
			{
				m_ForceModuleActive = value;
			}
}
		public float inputActionsPerSecond
{			get
			{
				return m_InputActionsPerSecond;
			}
			set
			{
				m_InputActionsPerSecond = value;
			}
}
		public float repeatDelay
{			get
			{
				return m_RepeatDelay;
			}
			set
			{
				m_RepeatDelay = value;
			}
}
		public string horizontalAxis
{			get
			{
				return m_HorizontalAxis;
			}
			set
			{
			}
}
		public string verticalAxis
{			get
			{
				return m_VerticalAxis;
			}
			set
			{
			}
}
		public string submitButton
{			get
			{
				return m_SubmitButton;
			}
			set
			{
			}
}
		public string cancelButton
{			get
			{
				return m_CancelButton;
			}
			set
			{
			}
}
		private RewiredStandaloneInputModule()
		{
		}

		protected override void Awake()
		{
		}

		public override void UpdateModule()
		{
		}

		public override bool IsModuleSupported()
		{
			return true;
		}

		public override bool ShouldActivateModule()
		{
			return false;
		}

		public override void ActivateModule()
		{
		}

		public override void DeactivateModule()
		{
			base.DeactivateModule();
			ClearSelection();
		}

		public override void Process()
		{
		}

		private bool ProcessTouchEvents()
		{
			return false;
		}

		private void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released)
		{
		}

		private bool SendSubmitEventToSelectedObject()
		{
			return false;
		}

		private Vector2 GetRawMoveVector()
		{
			return default;
		}

		private bool SendMoveEventToSelectedObject()
		{
			return false;
		}

		private void CheckButtonOrKeyMovement(out bool downHorizontal, out bool downVertical)
		{
			downHorizontal = default;
			downVertical = default;
		}

		private void ProcessMouseEvents()
		{
		}

		private void ProcessMouseEvent(int playerId, int pointerIndex)
		{
		}

		private bool SendUpdateEventToSelectedObject()
		{
			return false;
		}

		private void ProcessMousePress(MouseButtonEventData data)
		{
		}

		private void HandleMouseTouchDeselectionOnSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			m_HasFocus = hasFocus;
		}

		private bool ShouldIgnoreEventsOnNoFocus()
		{
			return false;
		}

		protected override void OnDestroy()
		{
		}

		protected override bool IsDefaultPlayer(int playerId)
		{
			return false;
		}

		private void InitializeRewired()
		{
		}

		private void SetupRewiredVars()
		{
		}

		private void SetUpRewiredPlayerMice()
		{
		}

		private void SetUpRewiredActions()
		{
		}

		private bool GetButton(Player player, int actionId)
		{
			return false;
		}

		private bool GetButtonDown(Player player, int actionId)
		{
			return false;
		}

		private bool GetNegativeButton(Player player, int actionId)
		{
			return false;
		}

		private bool GetNegativeButtonDown(Player player, int actionId)
		{
			return false;
		}

		private float GetAxis(Player player, int actionId)
		{
			//IL_0012: Expected I4, but got I8
			//IL_002c: Expected Obj, but got I4
			//IL_0056: Expected F4, but got I4
			int num = (int)(actionId & 0x80000000L);
			bool flag = num == 0;
			object obj = !flag;
			if (obj == null)
			{
				return player.GetAxis(actionId);
			}
			return 0f;
		}

		private void CheckEditorRecompile()
		{
		}

		private void OnEditorRecompile()
		{
			recompiling = true;
			ClearRewiredVars();
		}

		private void ClearRewiredVars()
		{
		}

		private bool DidAnyMouseMove()
		{
			return false;
		}

		private bool GetMouseButtonDownOnAnyMouse(int buttonIndex)
		{
			return false;
		}

		private void OnRewiredInitialized()
		{
			InitializeRewired();
		}

		private void OnRewiredShutDown()
		{
			ClearRewiredVars();
		}
	}
}
