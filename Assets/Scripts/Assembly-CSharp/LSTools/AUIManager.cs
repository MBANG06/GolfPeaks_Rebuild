using System.Collections.Generic;
using System;using UnityEngine;
namespace LSTools
{
	public abstract class AUIManager : AModule
	{
		private List<AUIPanel> m_InitializedPanels;

		protected override void HandleUninitialization()
		{
			ClearPanels();
		}

		protected void AddPanel(AUIPanel panel)
		{
		}

		protected void RemovePanel(AUIPanel panel, bool isClearing = false)
		{
			if (panel != null)
			{
				panel.Uninitialize();
				if (!isClearing)
				{
					bool flag = ((List<object>)(object)m_InitializedPanels).Remove((object)panel);
				}
			}
		}

		protected void ClearPanels()
		{
		}
	}
}
