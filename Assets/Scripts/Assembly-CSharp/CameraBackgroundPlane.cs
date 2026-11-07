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
		Transform transform = Transform;
		Vector3 localPosition = transform.localPosition;
		Vector3 initialPosition = default;
		m_InitialPosition = initialPosition;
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
	}
}
