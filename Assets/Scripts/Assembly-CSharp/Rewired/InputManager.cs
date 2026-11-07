using System.ComponentModel;
using Rewired.Utils.Interfaces;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;using System.Text.RegularExpressions;using Rewired.Platforms;using UnityEngine.Events;
namespace Rewired
{
	[AddComponentMenu("Rewired/Input Manager")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class InputManager : InputManager_Base
	{
		private bool ignoreRecompile;

		protected override void OnInitialized()
		{
			SubscribeEvents();
		}

		protected override void OnDeinitialized()
		{
			UnsubscribeEvents();
		}

		protected override void DetectPlatform()
		{
		}

		protected override void CheckRecompile()
		{
		}

		protected override IExternalTools GetExternalTools()
		{
			return null;
		}

		private bool CheckDeviceName(string searchPattern, string deviceName, string deviceModel)
		{
			if (Regex.IsMatch(deviceName, searchPattern, RegexOptions.IgnoreCase))
			{
				return true;
			}
			return Regex.IsMatch(deviceModel, searchPattern, RegexOptions.IgnoreCase);
		}

		private void SubscribeEvents()
		{
		}

		private void UnsubscribeEvents()
		{
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			OnSceneLoaded();
		}
	}
}
