namespace LSTools
{
	public abstract class AModule : CachedMonoBehaviour
	{
		protected readonly AEventBinder m_Binder;

		public bool IsInitialized { get; private set; }

		public void Initialize()
		{
		}

		public void Uninitialize()
		{
		}

		protected abstract void HandleInitialization();

		protected abstract void HandleUninitialization();
	}
}
