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
	}

	public void Initialize()
	{
	}

	public void UpdatePosition(CameraController cam)
	{
	}

	private void OnValidate()
	{
	}

	private void FindReferences()
	{
	}
}
