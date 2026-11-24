using System.Collections.Generic;
using UnityEngine;
using System;

namespace LSTools
{
	public class AComponentPool : CachedMonoBehaviour
	{
		[SerializeField]
		private APoolable m_Template;

		[SerializeField]
		private int m_InitialCount = 4;

		[SerializeField]
		[Tooltip("If true, spawned objects will not be parented to any objects and will return to pool on despawn")]
		private bool m_SpawnAtRootLevel;

		public bool IsInitialized { get; private set; }

		private HashSet<APoolable> m_ActiveObjects = new HashSet<APoolable>();

		private Stack<APoolable> m_InactiveObjects = new Stack<APoolable>();

		public const int DEFAULT_INITIAL_COUNT = 4;

		public APoolable Template
		{
			get
			{
				return m_Template;
			}
		}

		public void Initialize(APoolable template, int initialCount = 4, bool spawnAtRootLevel = false)
		{
			m_Template = template;
			Transform transform = template.Transform;
			Transform parent = Transform;
			transform.SetParent(parent);
			m_SpawnAtRootLevel = spawnAtRootLevel;
			Initialize();
		}

		public void Initialize()
		{
			if (m_Template != null && !IsInitialized)
			{
				m_Template.gameObject.SetActive(false);
				for (int i = 0; i < m_InitialCount; i++)
				{
					Create();
				}
				IsInitialized = true;
			}
		}

		public void Uninitialize()
		{
			ForceDespawnAll();
			IsInitialized = false;
		}

		public APoolable Spawn()
		{
			if (m_InactiveObjects.Count <= 0)
			{
				Create();
			}
			if (m_InactiveObjects.Count < 1)
			{
				return null;
			}
			APoolable aPoolable = m_InactiveObjects.Pop();
			aPoolable.Spawn();
			m_ActiveObjects.Add(aPoolable);
			aPoolable.gameObject.SetActive(true);
			if (m_SpawnAtRootLevel)
			{
				aPoolable.Transform.parent = null;
			}
			return aPoolable;
		}

		public void Despawn(APoolable obj)
		{
			if (!m_ActiveObjects.Contains(obj))
			{
				return;
			}
			m_ActiveObjects.Remove(obj);
			obj.gameObject.SetActive(false);
			obj.PoolDespawn();
			m_InactiveObjects.Push(obj);
			if (m_SpawnAtRootLevel)
			{
				obj.Transform.parent = Transform;
			}
		}

		public void ForceDespawnAll()
		{
			foreach (APoolable activeObject in m_ActiveObjects)
			{
				if (activeObject != null)
				{
					activeObject.gameObject.SetActive(false);
					activeObject.PoolDespawn();
					m_InactiveObjects.Push(activeObject);
				}
			}
			m_ActiveObjects.Clear();
		}

		private void Create()
		{
			if (m_Template != null)
			{
				APoolable aPoolable = UnityEngine.Object.Instantiate(m_Template, Transform);
				aPoolable.gameObject.SetActive(false);
				aPoolable.Create(this);
				m_InactiveObjects.Push(aPoolable);
			}
		}
	}
}
