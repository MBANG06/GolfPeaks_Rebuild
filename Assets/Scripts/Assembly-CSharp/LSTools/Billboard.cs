using System;
using UnityEngine;

namespace LSTools
{
	[ExecuteInEditMode]
	public class Billboard : CachedMonoBehaviour
	{
		public enum EBillboardAxis
		{
			Up = 0,
			Down = 1,
			Left = 2,
			Right = 3,
			Forward = 4,
			Back = 5
		}

		[SerializeField]
		public bool m_ReverseFace;

		[SerializeField]
		public EBillboardAxis m_Axis;

		[NonSerialized]
		private Camera m_Camera;

		[NonSerialized]
		private Transform m_CameraTransform;

		private void Awake()
		{
			Component component = ((!m_Camera) ? (m_Camera = Camera.main) : m_Camera);
			Transform cameraTransform = component.transform;
			m_CameraTransform = cameraTransform;
		}

		private void Update()
		{
		}

		public static Vector3 GetAxis(EBillboardAxis refAxis)
		{
			return default;
		}
	}
}
