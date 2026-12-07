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
			Invoke(Array.Empty<object>());
		}

		protected override void HandleInvoke(object action, params object[] p)
		{
			if (action == null)
			{
				throw new NullReferenceException();
			}
			if (action is Action a)
			{
				a();
				return;
			}
			throw new InvalidCastException();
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
			Invoke(new object[] { t });
		}

		protected override void HandleInvoke(object action, params object[] p)
		{
			if (action == null)
			{
				throw new NullReferenceException();
			}
			if (action is Action<T> action2)
			{
				action2((T)p[0]);
				return;
			}
			if (action is Action action3)
			{
				action3();
				return;
			}
			throw new InvalidCastException();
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
			Invoke(new object[] { t1, t2 });
		}

		protected override void HandleInvoke(object action, params object[] p)
		{
			if (action == null)
			{
				throw new NullReferenceException();
			}
			if (action is Action<T1, T2> action2)
			{
				action2((T1)p[0], (T2)p[1]);
				return;
			}
			if (action is Action<T1> action3)
			{
				action3((T1)p[0]);
				return;
			}
			if (action is Action action4)
			{
				action4();
				return;
			}
			throw new InvalidCastException();
		}
	}
}
