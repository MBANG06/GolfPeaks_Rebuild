using System.Collections.Generic;
using System;using System.Runtime.CompilerServices;using System.Security.Cryptography;using UnityEngine;
namespace LSTools
{
	public static class LSIListExt
	{
		public static void Shuffle<T>(this IList<T> list)
		{
			int count = list.Count;
			if (count < 2)
			{
				return;
			}
			RNGCryptoServiceProvider rngCryptoServiceProvider = new RNGCryptoServiceProvider();
			byte[] array = new byte[1];
			for (int i = count; i > 1; i--)
			{
				int num;
				do
				{
					rngCryptoServiceProvider.GetBytes(array);
					num = array[0];
				}
				while (255 / i * i <= num);
				int index = num % i;
				T value = list[index];
				list[index] = list[i - 1];
				list[i - 1] = value;
			}
		}

		public static T GetRandom<T>(this IList<T> list)
		{
			return list[UnityEngine.Random.Range(0, list.Count)];
		}
	}
}
