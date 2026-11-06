using System;

namespace LSTools
{
	public class AEventBinder : ABaseEventBinder
	{
		public void Bind(AEvent e, Action action)
		{
		}

		public void Unbind(AEvent e, Action action)
		{
		}

		public void Bind<T>(AEvent<T> e, Action action)
		{
		}

		public void Bind<T>(AEvent<T> e, Action<T> action)
		{
		}

		public void Unbind<T>(AEvent<T> e, Action action)
		{
		}

		public void Unbind<T>(AEvent<T> e, Action<T> action)
		{
		}

		public void Bind<T1, T2>(AEvent<T1, T2> e, Action action)
		{
		}

		public void Bind<T1, T2>(AEvent<T1, T2> e, Action<T1> action)
		{
		}

		public void Bind<T1, T2>(AEvent<T1, T2> e, Action<T1, T2> action)
		{
		}

		public void Unbind<T1, T2>(AEvent<T1, T2> e, Action action)
		{
		}

		public void Unbind<T1, T2>(AEvent<T1, T2> e, Action<T1> action)
		{
		}

		public void Unbind<T1, T2>(AEvent<T1, T2> e, Action<T1, T2> action)
		{
		}
	}
}
