using System.Collections.Generic;

namespace LSTools
{
	public abstract class ASceneManager : CachedMonoBehaviour
	{
		public readonly AEvent OnInitialized;

		protected List<AModule> m_InitializedModules;

		public bool IsInitialized { get; private set; }

		public void Initialize()
		{
		}

		public void Uninitialize()
		{
		}

		protected abstract void HandleInitialization();

		protected abstract void HandleUninitialization();

		protected void AddModule(AModule module)
		{
		}

		protected void RemoveModule(AModule module, bool isClearing = false)
		{
		}

		protected void ClearModules()
		{
		}
	}
}
