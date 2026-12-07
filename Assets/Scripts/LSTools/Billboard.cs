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
			if (m_CameraTransform != null)
			{
				Transform.LookAt(Transform.position + m_CameraTransform.rotation * (m_ReverseFace ? Vector3.forward : Vector3.back), m_CameraTransform.rotation * GetAxis(m_Axis));
			}
		}

		public static Vector3 GetAxis(EBillboardAxis refAxis)
		{
			switch (refAxis)
			{
				case EBillboardAxis.Down:
					return Vector3.down;
				case EBillboardAxis.Left:
					return Vector3.left;
				case EBillboardAxis.Right:
					return Vector3.right;
				case EBillboardAxis.Forward:
					return Vector3.forward;
				case EBillboardAxis.Back:
					return Vector3.back;
				default:
					return Vector3.up;
			}
		}
	}
}
