using System.Collections.Generic;
using System;using UnityEngine;
namespace LSTools
{
	public abstract class AGameManager : ASISingleton<AGameManager>
	{
		protected List<AModule> m_InitializedModules;

		protected readonly AEventBinder m_Binder;

		protected virtual bool m_InitializeOnAwake 		{
			get
			{
				return true;
			}
		}

		protected override void Awake()
		{
		}

		protected override void HandleInitialization()
		{
		}

		protected override void HandleUninitialization()
		{
		}

		protected void AddModule(AModule module)
		{
		}

		private void RemoveModule(AModule module, bool isClearing = false)
		{
			if (module != null)
			{
				module.Uninitialize();
				if (!isClearing)
				{
					bool flag = ((List<object>)(object)m_InitializedModules).Remove((object)module);
				}
			}
		}

		private void ClearModules()
		{
		}
	}
}
