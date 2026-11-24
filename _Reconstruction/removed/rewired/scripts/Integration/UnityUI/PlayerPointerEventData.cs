using Rewired.UI;
using UnityEngine.EventSystems;
using System;using System.Text;
namespace Rewired.Integration.UnityUI
{
	public class PlayerPointerEventData : PointerEventData
	{
		public int playerId { get; set; }

		public int inputSourceIndex { get; set; }

		public IMouseInputSource mouseSource { get; set; }

		public ITouchInputSource touchSource { get; set; }

		public PointerEventType sourceType { get; set; }

		public int buttonIndex { get; set; }

		public PlayerPointerEventData(EventSystem eventSystem)
			: base(eventSystem)
		{
			//IL_0024: Expected I4, but got I8
			playerId = -1;
			buttonIndex = -1;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
