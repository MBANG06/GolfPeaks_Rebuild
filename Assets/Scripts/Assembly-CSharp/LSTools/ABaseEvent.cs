using System.Collections.Generic;

namespace LSTools
{
	public abstract class ABaseEvent
	{
		private readonly HashSet<object> m_Actions;

		public void AddListener(object action)
		{
		}

		public void RemoveListener(object action)
		{
		}

		public void ClearListeners()
		{
		}

		protected void Invoke(params object[] p)
		{
		}

		protected abstract void HandleInvoke(object action, params object[] p);
	}
}
