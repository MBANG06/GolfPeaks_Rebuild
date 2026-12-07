using System;
using UnityEngine;

namespace LSTools
{
	public abstract class ASISingleton<T> : CachedMonoBehaviour where T : ASISingleton<T>
	{
		private static T m_Instance;

		private static bool m_ApplicationIsQuitting;

		public static T Instance
		{
			get
			{
				if (m_ApplicationIsQuitting || !Application.isPlaying)
				{
					return m_Instance;
				}
				if (m_Instance == null)
				{
					GameObject gameObject = new GameObject(typeof(T).Name);
					m_Instance = gameObject.AddComponent<T>();
					if (m_Instance != null && !m_Instance.IsInitialized)
					{
						m_Instance.Initialize();
					}
				}
				return m_Instance;
			}
		}

		protected virtual bool m_DontDestroyOnLoad
		{
			get
			{
				return true;
			}
		}

		public bool IsInitialized { get; protected set; }

		protected static void ResetQuittingFlag()
		{
			m_ApplicationIsQuitting = false;
		}

		protected static void MarkApplicationQuitting()
		{
			m_ApplicationIsQuitting = true;
		}

		protected virtual void Awake()
		{
			m_ApplicationIsQuitting = false;
			if (m_Instance != null && m_Instance != this)
			{
				Destroy(gameObject);
				return;
			}
			m_Instance = (T)this;
			if (m_DontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		protected virtual void OnApplicationQuit()
		{
			m_ApplicationIsQuitting = true;
			Uninitialize();
		}

		protected virtual void OnDestroy()
		{
			if (m_Instance == this)
			{
				Uninitialize();
				m_Instance = null;
			}
		}

		public void Initialize()
		{
			if (!IsInitialized)
			{
				HandleInitialization();
				IsInitialized = true;
			}
		}

		protected virtual void HandleInitialization()
		{
		}

		public void Uninitialize()
		{
			if (IsInitialized)
			{
				HandleUninitialization();
				IsInitialized = false;
			}
		}

		protected virtual void HandleUninitialization()
		{
		}
	}
}
