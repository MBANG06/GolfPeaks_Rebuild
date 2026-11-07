using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Text;using Rewired.Utils.Libraries.TinyJson;
namespace Rewired.Data
{
	public class UserDataStore_PlayerPrefs : UserDataStore
	{
		private class ControllerAssignmentSaveInfo
		{
			public class PlayerInfo
			{
				public int id;

				public bool hasKeyboard;

				public bool hasMouse;

				public JoystickInfo[] joysticks;

				public int joystickCount 				{
					get
					{
						JoystickInfo[] array = joysticks;
						if (joysticks != null)
						{
							return array.Length;
						}
						return 0;
					}
				}

				public int IndexOfJoystick(int joystickId)
				{
					return 0;
				}

				public bool ContainsJoystick(int joystickId)
				{
					int num = IndexOfJoystick(joystickId);
					int num2 = ~num;
					return (byte)(num2 >> 31) != 0;
				}
			}

			public class JoystickInfo
			{
				public Guid instanceGuid;

				public string hardwareIdentifier;

				public int id;
			}

			public PlayerInfo[] players;

			public int playerCount 			{
				get
				{
					PlayerInfo[] array = players;
					if (players != null)
					{
						return array.Length;
					}
					return 0;
				}
			}

			public ControllerAssignmentSaveInfo()
			{
			}

			public ControllerAssignmentSaveInfo(int playerCount)
			{
			}

			public int IndexOfPlayer(int playerId)
			{
				return 0;
			}

			public bool ContainsPlayer(int playerId)
			{
				int num = IndexOfPlayer(playerId);
				int num2 = ~num;
				return (byte)(num2 >> 31) != 0;
			}
		}

		private class JoystickAssignmentHistoryInfo
		{
			public readonly Joystick joystick;

			public readonly int oldJoystickId;

			public JoystickAssignmentHistoryInfo(Joystick joystick, int oldJoystickId)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CLoadJoystickAssignmentsDeferred_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UserDataStore_PlayerPrefs _003C_003E4__this;

			object IEnumerator<object>.Current
{				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
}
			object IEnumerator.Current
{				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
}
			[DebuggerHidden]
			public _003CLoadJoystickAssignmentsDeferred_003Ed__80(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const string thisScriptName = "UserDataStore_PlayerPrefs";

		private const string logPrefix = "Rewired: ";

		private const string editorLoadedMessage = "\n***IMPORTANT:*** Changes made to the Rewired Input Manager configuration after the last time XML data was saved WILL NOT be used because the loaded old saved data has overwritten these values. If you change something in the Rewired Input Manager such as a Joystick Map or Input Behavior settings, you will not see these changes reflected in the current configuration. Clear PlayerPrefs using the inspector option on the UserDataStore_PlayerPrefs component.";

		private const string playerPrefsKeySuffix_controllerAssignments = "ControllerAssignments";

		private const int controllerMapPPKeyVersion_original = 0;

		private const int controllerMapPPKeyVersion_includeDuplicateJoystickIndex = 1;

		private const int controllerMapPPKeyVersion_supportDisconnectedControllers = 2;

		private const int controllerMapPPKeyVersion_includeFormatVersion = 2;

		private const int controllerMapPPKeyVersion = 2;

		[Tooltip("Should this script be used? If disabled, nothing will be saved or loaded.")]
		[SerializeField]
		private bool isEnabled;

		[SerializeField]
		[Tooltip("Should saved data be loaded on start?")]
		private bool loadDataOnStart;

		[Tooltip("Should Player Joystick assignments be saved and loaded? This is not totally reliable for all Joysticks on all platforms. Some platforms/input sources do not provide enough information to reliably save assignments from session to session and reboot to reboot.")]
		[SerializeField]
		private bool loadJoystickAssignments;

		[SerializeField]
		[Tooltip("Should Player Keyboard assignments be saved and loaded?")]
		private bool loadKeyboardAssignments;

		[Tooltip("Should Player Mouse assignments be saved and loaded?")]
		[SerializeField]
		private bool loadMouseAssignments;

		[SerializeField]
		[Tooltip("The PlayerPrefs key prefix. Change this to change how keys are stored in PlayerPrefs. Changing this will make saved data already stored with the old key no longer accessible.")]
		private string playerPrefsKeyPrefix;

		[NonSerialized]
		private bool allowImpreciseJoystickAssignmentMatching;

		[NonSerialized]
		private bool deferredJoystickAssignmentLoadPending;

		[NonSerialized]
		private bool wasJoystickEverDetected;

		[NonSerialized]
		private List<int> __allActionIds;

		[NonSerialized]
		private string __allActionIdsString;

		public bool IsEnabled
{			get
			{
				return isEnabled;
			}
			set
			{
				isEnabled = value;
			}
}
		public bool LoadDataOnStart
{			get
			{
				return loadDataOnStart;
			}
			set
			{
				loadDataOnStart = value;
			}
}
		public bool LoadJoystickAssignments
{			get
			{
				return loadJoystickAssignments;
			}
			set
			{
				loadJoystickAssignments = value;
			}
}
		public bool LoadKeyboardAssignments
{			get
			{
				return loadKeyboardAssignments;
			}
			set
			{
				loadKeyboardAssignments = value;
			}
}
		public bool LoadMouseAssignments
{			get
			{
				return loadMouseAssignments;
			}
			set
			{
				loadMouseAssignments = value;
			}
}
		public string PlayerPrefsKeyPrefix
{			get
			{
				return playerPrefsKeyPrefix;
			}
			set
			{
				playerPrefsKeyPrefix = value;
			}
}
		private string playerPrefsKey_controllerAssignments => null;

		private bool loadControllerAssignments 		{
			get
			{
				//IL_0016: Expected Obj, but got I4
				bool flag = (byte)(~(loadKeyboardAssignments ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj != null || ~(loadMouseAssignments ? 1u : 0u) == 0)
				{
					return true;
				}
				bool flag2 = !loadJoystickAssignments;
				return !flag2;
			}
		}

		private List<int> allActionIds => null;

		private string allActionIdsString => null;

		public override void Save()
		{
		}

		public override void SaveControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
		}

		public override void SaveControllerData(ControllerType controllerType, int controllerId)
		{
		}

		public override void SavePlayerData(int playerId)
		{
		}

		public override void SaveInputBehavior(int playerId, int behaviorId)
		{
		}

		public override void Load()
		{
		}

		public override void LoadControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
		}

		public override void LoadControllerData(ControllerType controllerType, int controllerId)
		{
		}

		public override void LoadPlayerData(int playerId)
		{
		}

		public override void LoadInputBehavior(int playerId, int behaviorId)
		{
		}

		protected override void OnInitialize()
		{
			//IL_0021: Expected Obj, but got I4
			//IL_0045: Expected Obj, but got I4
			if (~(loadDataOnStart ? 1u : 0u) != 0)
			{
				return;
			}
			Load();
			bool flag = (byte)(~(loadKeyboardAssignments ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				bool flag2 = (byte)(~(loadMouseAssignments ? 1u : 0u)) != 0;
				object obj2 = !flag2;
				if (obj2 == null && ~(loadJoystickAssignments ? 1u : 0u) != 0)
				{
					return;
				}
			}
			ReInput.ControllerHelper controllers = ReInput.controllers;
			int joystickCount = controllers.joystickCount;
			if (joystickCount >= 1)
			{
				wasJoystickEverDetected = true;
				bool flag3 = SaveControllerAssignments();
			}
		}

		protected override void OnControllerConnected(ControllerStatusChangedEventArgs args)
		{
		}

		protected override void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
		{
		}

		protected override void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
		{
			//IL_002f: Expected Obj, but got I4
			//IL_0053: Expected Obj, but got I4
			if (~(isEnabled ? 1u : 0u) != 0)
			{
				return;
			}
			bool flag = (byte)(~(loadKeyboardAssignments ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				bool flag2 = (byte)(~(loadMouseAssignments ? 1u : 0u)) != 0;
				object obj2 = !flag2;
				if (obj2 == null && ~(loadJoystickAssignments ? 1u : 0u) != 0)
				{
					return;
				}
			}
			bool flag3 = SaveControllerAssignments();
		}

		public override void SaveControllerMap(int playerId, ControllerMap controllerMap)
		{
			if (controllerMap != null)
			{
				ReInput.PlayerHelper players = ReInput.players;
				Player player = players.GetPlayer(playerId);
				if (player != null)
				{
					SaveControllerMap(player, controllerMap);
				}
			}
		}

		public override ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			return null;
		}

		private int LoadAll()
		{
			return 0;
		}

		private int LoadPlayerDataNow(int playerId)
		{
			return 0;
		}

		private int LoadPlayerDataNow(Player player)
		{
			return 0;
		}

		private int LoadAllJoystickCalibrationData()
		{
			return 0;
		}

		private int LoadJoystickCalibrationData(Joystick joystick)
		{
			if (joystick != null)
			{
				string joystickCalibrationMapXml = GetJoystickCalibrationMapXml(joystick);
				return joystick.ImportCalibrationMapFromXmlString(joystickCalibrationMapXml) ? 1 : 0;
			}
			return 0;
		}

		private int LoadJoystickCalibrationData(int joystickId)
		{
			return 0;
		}

		private int LoadJoystickData(int joystickId)
		{
			return 0;
		}

		private int LoadControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
		{
			return 0;
		}

		private int LoadControllerDataNow(ControllerType controllerType, int controllerId)
		{
			if (controllerType == ControllerType.Joystick)
			{
				return LoadJoystickCalibrationData(controllerId);
			}
			return 0;
		}

		private int LoadControllerMaps(int playerId, ControllerType controllerType, int controllerId)
		{
			return 0;
		}

		private ControllerMap LoadControllerMap(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			return null;
		}

		private int LoadInputBehaviors(int playerId)
		{
			return 0;
		}

		private int LoadInputBehaviorNow(int playerId, int behaviorId)
		{
			return 0;
		}

		private int LoadInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
			return 0;
		}

		private bool LoadControllerAssignmentsNow()
		{
			//IL_003d: Expected Obj, but got I4
			ControllerAssignmentSaveInfo controllerAssignmentSaveInfo = LoadControllerAssignmentData();
			if (controllerAssignmentSaveInfo != null)
			{
				bool flag = (byte)(~(loadKeyboardAssignments ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj != null || ~(loadMouseAssignments ? 1u : 0u) == 0)
				{
					bool flag2 = LoadKeyboardAndMouseAssignmentsNow(controllerAssignmentSaveInfo);
				}
				if (~(loadJoystickAssignments ? 1u : 0u) == 0)
				{
					bool flag3 = LoadJoystickAssignmentsNow(controllerAssignmentSaveInfo);
				}
				return true;
			}
			return false;
		}

		private bool LoadKeyboardAndMouseAssignmentsNow(ControllerAssignmentSaveInfo data)
		{
			return false;
		}

		private bool LoadJoystickAssignmentsNow(ControllerAssignmentSaveInfo data)
		{
			return false;
		}

		private ControllerAssignmentSaveInfo LoadControllerAssignmentData()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CLoadJoystickAssignmentsDeferred_003Ed__80))]
		private IEnumerator LoadJoystickAssignmentsDeferred()
		{
			return null;
		}

		private void SaveAll()
		{
		}

		private void SavePlayerDataNow(int playerId)
		{
			ReInput.PlayerHelper players = ReInput.players;
			Player player = players.GetPlayer(playerId);
			SavePlayerDataNow(player);
			PlayerPrefs.Save();
		}

		private void SavePlayerDataNow(Player player)
		{
		}

		private void SaveAllJoystickCalibrationData()
		{
		}

		private void SaveJoystickCalibrationData(int joystickId)
		{
			ReInput.ControllerHelper controllers = ReInput.controllers;
			Joystick joystick = controllers.GetJoystick(joystickId);
			SaveJoystickCalibrationData(joystick);
		}

		private void SaveJoystickCalibrationData(Joystick joystick)
		{
		}

		private void SaveJoystickData(int joystickId)
		{
		}

		private void SaveControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
		{
			SaveControllerMaps(playerId, controllerType, controllerId);
			if (controllerType == ControllerType.Joystick)
			{
				SaveJoystickCalibrationData(controllerId);
			}
			PlayerPrefs.Save();
			PlayerPrefs.Save();
		}

		private void SaveControllerDataNow(ControllerType controllerType, int controllerId)
		{
			if (controllerType == ControllerType.Joystick)
			{
				SaveJoystickCalibrationData(controllerId);
			}
			PlayerPrefs.Save();
		}

		private void SaveControllerMaps(Player player, PlayerSaveData playerSaveData)
		{
		}

		private void SaveControllerMaps(int playerId, ControllerType controllerType, int controllerId)
		{
		}

		private void SaveControllerMap(Player player, ControllerMap controllerMap)
		{
		}

		private void SaveInputBehaviors(Player player, PlayerSaveData playerSaveData)
		{
		}

		private void SaveInputBehaviorNow(int playerId, int behaviorId)
		{
			ReInput.PlayerHelper players = ReInput.players;
			Player player = players.GetPlayer(playerId);
			if (player != null)
			{
				ReInput.MappingHelper mapping = ReInput.mapping;
				InputBehavior inputBehavior = mapping.GetInputBehavior(playerId, behaviorId);
				if (inputBehavior != null)
				{
					SaveInputBehaviorNow(player, inputBehavior);
					PlayerPrefs.Save();
				}
			}
		}

		private void SaveInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
		}

		private bool SaveControllerAssignments()
		{
			return false;
		}

		private bool ControllerAssignmentSaveDataExists()
		{
			return false;
		}

		private string GetBasePlayerPrefsKey(Player player)
		{
			return null;
		}

		private string GetControllerMapPlayerPrefsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			return null;
		}

		private string GetControllerMapKnownActionIdsPlayerPrefsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			return null;
		}

		private static string GetControllerMapPlayerPrefsKeyCommonSuffix(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			return null;
		}

		private string GetJoystickCalibrationMapPlayerPrefsKey(Joystick joystick)
		{
			return null;
		}

		private string GetInputBehaviorPlayerPrefsKey(Player player, int inputBehaviorId)
		{
			return null;
		}

		private string GetControllerMapXml(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			return null;
		}

		private List<int> GetControllerMapKnownActionIds(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			return null;
		}

		private string GetJoystickCalibrationMapXml(Joystick joystick)
		{
			return null;
		}

		private string GetInputBehaviorXml(Player player, int id)
		{
			return null;
		}

		private void AddDefaultMappingsForNewActions(ControllerIdentifier controllerIdentifier, ControllerMap controllerMap, List<int> knownActionIds)
		{
		}

		private Joystick FindJoystickPrecise(ControllerAssignmentSaveInfo.JoystickInfo joystickInfo)
		{
			return null;
		}

		private bool TryFindJoysticksImprecise(ControllerAssignmentSaveInfo.JoystickInfo joystickInfo, out List<Joystick> matches)
		{
			matches = null;
			return false;
		}

		private static int GetDuplicateIndex(Player player, ControllerIdentifier controllerIdentifier)
		{
			return 0;
		}

		private void RefreshLayoutManager(int playerId)
		{
		}

		private static Type GetControllerMapType(ControllerType controllerType)
		{
			return null;
		}
	}
}
