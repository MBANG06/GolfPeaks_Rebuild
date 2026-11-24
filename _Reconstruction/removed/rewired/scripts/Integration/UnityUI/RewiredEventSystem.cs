using UnityEngine;
using UnityEngine.EventSystems;
using System;
namespace Rewired.Integration.UnityUI
{
	[AddComponentMenu("Rewired/Rewired Event System")]
	public class RewiredEventSystem : EventSystem
	{
		[SerializeField]
		[Tooltip("If enabled, the Event System will be updated every frame even if other Event Systems are enabled. Otherwise, only EventSystem.current will be updated.")]
		private bool _alwaysUpdate;

		public bool alwaysUpdate
{			get
			{
				return _alwaysUpdate;
			}
			set
			{
				_alwaysUpdate = value;
			}
}
		protected override void Update()
		{
		}
	}
}
