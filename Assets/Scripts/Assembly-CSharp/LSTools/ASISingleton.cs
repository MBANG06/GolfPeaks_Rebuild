using System;using System.Runtime.CompilerServices;using UnityEngine;namespace LSTools
{
	public abstract class ASISingleton<T> : CachedMonoBehaviour where T : ASISingleton<T>
	{
		private static T m_Instance;

		public static T Instance => null;

		protected virtual bool m_DontDestroyOnLoad 		{
			get
			{
				return true;
			}
		}

		public bool IsInitialized { get; protected set; }
		protected virtual void Awake()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnDestroy()
		{
		}

		protected void Initialize()
		{
		}

		protected virtual void HandleInitialization()
		{
		}

		protected void Uninitialize()
		{
		}

		protected virtual void HandleUninitialization()
		{
		}
	}
}
