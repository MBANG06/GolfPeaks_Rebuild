using System.Collections.Generic;
using System;
namespace LSTools
{
	public abstract class ABaseEvent
	{
		private readonly HashSet<object> m_Actions;

		public void AddListener(object action)
		{
			bool flag = m_Actions.Add(action);
		}

		public void RemoveListener(object action)
		{
			bool flag = m_Actions.Remove(action);
		}

		public void ClearListeners()
		{
			m_Actions.Clear();
		}

		protected void Invoke(params object[] p)
		{
		}

		protected abstract void HandleInvoke(object action, params object[] p);
	}
}
