using LSTools;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CameraBackgroundPlane : CachedMonoBehaviour
{
	[SerializeField]
	private SpriteRenderer m_Renderer;

	private Vector3 m_InitialPosition;

	private const float OFFSET_VALUE = -0.03f;

	private void Awake()
	{
		FindReferences();
	}

	public void Initialize()
	{
		m_InitialPosition = Transform.localPosition;
	}

	public void UpdatePosition(CameraController cam)
	{
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
		if (m_Renderer == null)
		{
			m_Renderer = GetComponent<SpriteRenderer>();
		}
	}
}
