using System;

namespace LSTools
{
	public class AEvent : ABaseEvent
	{
		public void AddListener(Action action)
		{
		}

		public void RemoveListener(Action action)
		{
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
		}

		public void RemoveListener(Action<T> action)
		{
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
		}

		public void RemoveListener(Action<T1, T2> action)
		{
		}

		public void Invoke(T1 t1, T2 t2)
		{
		}

		protected override void HandleInvoke(object action, params object[] p)
		{
		}
	}
}
