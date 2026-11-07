using UnityEngine;namespace LSTools
{
	public abstract class AModule : CachedMonoBehaviour
	{
		protected readonly AEventBinder m_Binder;

		public bool IsInitialized { get; private set; }

		public void Initialize()
		{
			//IL_0016: Expected Obj, but got I4
			bool flag = (byte)(~(IsInitialized ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				HandleInitialization();
				IsInitialized = true;
			}
		}

		public void Uninitialize()
		{
			if (~(IsInitialized ? 1u : 0u) == 0)
			{
				HandleUninitialization();
				IsInitialized = false;
			}
			m_Binder.Unbind();
		}

		protected abstract void HandleInitialization();

		protected abstract void HandleUninitialization();
	}
}
