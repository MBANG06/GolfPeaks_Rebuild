using System;
using UnityEngine;

namespace LSTools
{
	public abstract class CachedMonoBehaviour : MonoBehaviour
	{
		[NonSerialized]
		private Transform m_Transform;

		public Transform Transform 		{
			get
			{
				return (!(m_Transform == null)) ? m_Transform : (m_Transform = transform);
			}
		}
	}
}
