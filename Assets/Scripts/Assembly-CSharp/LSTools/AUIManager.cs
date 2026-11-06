using System.Collections.Generic;

namespace LSTools
{
	public abstract class AUIManager : AModule
	{
		private List<AUIPanel> m_InitializedPanels;

		protected override void HandleUninitialization()
		{
		}

		protected void AddPanel(AUIPanel panel)
		{
		}

		protected void RemovePanel(AUIPanel panel, bool isClearing = false)
		{
		}

		protected void ClearPanels()
		{
		}
	}
}
