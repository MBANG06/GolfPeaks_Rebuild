using System;
using System.Collections.Generic;
using UnityEngine;

namespace LSTools
{
	public abstract class ASceneManager : CachedMonoBehaviour
	{
		public readonly AEvent OnInitialized;

		protected List<AModule> m_InitializedModules;

		public bool IsInitialized { get; private set; }

		protected ASceneManager()
		{
			OnInitialized = new AEvent();
			m_InitializedModules = new List<AModule>();
		}

		public void Initialize()
		{
			if (!IsInitialized)
			{
				HandleInitialization();
				IsInitialized = true;
				OnInitialized.Invoke();
			}
		}

		public void Uninitialize()
		{
			if (IsInitialized)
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
			if (module != null)
			{
				module.Initialize();
				m_InitializedModules.Add(module);
			}
		}

		protected void RemoveModule(AModule module, bool isClearing = false)
		{
			if (module != null)
			{
				module.Uninitialize();
				if (!isClearing)
				{
					m_InitializedModules.Remove(module);
				}
			}
		}

		protected void ClearModules()
		{
			for (int i = m_InitializedModules.Count - 1; i >= 0; i--)
			{
				RemoveModule(m_InitializedModules[i], true);
			}
			m_InitializedModules.Clear();
		}
	}
}
