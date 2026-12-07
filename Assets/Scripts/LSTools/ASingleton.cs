using UnityEngine;

namespace LSTools
{
	public abstract class ASingleton<T> : CachedMonoBehaviour where T : MonoBehaviour
	{
		private static T m_Instance;

		public static T Instance
		{
			get
			{
				if ((Object)m_Instance == null)
				{
					m_Instance = Object.FindObjectOfType<T>();
				}
				return m_Instance;
			}
		}
	}
}
