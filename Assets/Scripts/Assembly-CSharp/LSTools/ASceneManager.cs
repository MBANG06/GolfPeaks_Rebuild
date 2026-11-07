using System.Collections.Generic;
using System;using UnityEngine;
namespace LSTools
{
	public abstract class ASceneManager : CachedMonoBehaviour
	{
		public readonly AEvent OnInitialized;

		protected List<AModule> m_InitializedModules;

		public bool IsInitialized { get; private set; }

		public void Initialize()
		{
			if (~(IsInitialized ? 1u : 0u) != 0)
			{
				HandleInitialization();
				IsInitialized = true;
				OnInitialized.Invoke();
			}
		}

		public void Uninitialize()
		{
			if (~(IsInitialized ? 1u : 0u) == 0)
			{
				ClearModules();
				HandleUninitialization();
				IsInitialized = false;
			}
		}

		protected abstract void HandleInitialization();

		protected abstract void HandleUninitialization();

		protected void AddModule(AModule module)
		{
		}

		protected void RemoveModule(AModule module, bool isClearing = false)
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

		protected void ClearModules()
		{
		}
	}
}
