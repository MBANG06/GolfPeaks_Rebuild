using System;
using UnityEngine;
namespace LSTools
{
	public class AEvent : ABaseEvent
	{
		public void AddListener(Action action)
		{
			AddListener((object)action);
		}

		public void RemoveListener(Action action)
		{
			RemoveListener((object)action);
		}

		public void Invoke()
		{
		}

		protected override void HandleInvoke(object action, params object[] p)
		{
		}
	}
	public class AEvent<T> : ABaseEvent
	{
		public void AddListener(Action<T> action)
		{
			AddListener((object)action);
		}

		public void RemoveListener(Action<T> action)
		{
			RemoveListener((object)action);
		}

		public void Invoke(T t)
		{
		}

		protected override void HandleInvoke(object action, params object[] p)
		{
		}
	}
	public class AEvent<T1, T2> : ABaseEvent
	{
		public void AddListener(Action<T1, T2> action)
		{
			AddListener((object)action);
		}

		public void RemoveListener(Action<T1, T2> action)
		{
			RemoveListener((object)action);
		}

		public void Invoke(T1 t1, T2 t2)
		{
		}

		protected override void HandleInvoke(object action, params object[] p)
		{
		}
	}
}
