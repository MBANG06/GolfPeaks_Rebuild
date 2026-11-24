using System.Collections.Generic;
using System;using System.Runtime.CompilerServices;
namespace LSTools
{
	public static class LSQueueExt
	{
		public static void Enqueue<T>(this Queue<T> queue, IList<T> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				queue.Enqueue(list[i]);
			}
		}
	}
}
