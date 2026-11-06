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
	}

	private void Update()
	{
	}
}
