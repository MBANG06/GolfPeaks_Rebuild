using System.Collections.Generic;

namespace LSTools
{
	public abstract class AGameManager : ASISingleton<AGameManager>
	{
		protected List<AModule> m_InitializedModules;

		protected readonly AEventBinder m_Binder;

		protected virtual bool m_InitializeOnAwake => false;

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
		}

		private void ClearModules()
		{
		}
	}
}
