using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class CameraBackgroundManager : CachedMonoBehaviour
{
	[SerializeField]
	private List<CameraBackgroundPlane> m_Planes;

	private CameraController m_Camera;

	public void Initialize(CameraController cam)
	{
		m_Camera = cam;
		for (int i = 0; i < m_Planes.Count; i++)
		{
			if (m_Planes[i] != null)
			{
				m_Planes[i].Initialize();
			}
		}
	}

	private void Update()
	{
		if (m_Camera != null)
		{
			for (int i = 0; i < m_Planes.Count; i++)
			{
				if (m_Planes[i] != null)
				{
					m_Planes[i].UpdatePosition(m_Camera);
				}
			}
		}
	}
}
