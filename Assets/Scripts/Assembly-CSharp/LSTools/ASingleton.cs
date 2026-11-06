using UnityEngine;

namespace LSTools
{
	public abstract class ASingleton<T> : CachedMonoBehaviour where T : MonoBehaviour
	{
		private static T m_Instance;

		public static T Instance => null;
	}
}
