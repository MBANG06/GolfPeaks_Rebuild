using System.Collections.Generic;
using System;
namespace LSTools
{
	public abstract class ABaseEvent
	{
		private readonly HashSet<object> m_Actions;

		protected ABaseEvent()
		{
			m_Actions = new HashSet<object>();
		}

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
			List<object> list = new List<object>(m_Actions);
			foreach (object action in list)
			{
				HandleInvoke(action, p);
			}
		}

		protected abstract void HandleInvoke(object action, params object[] p);
	}
}
