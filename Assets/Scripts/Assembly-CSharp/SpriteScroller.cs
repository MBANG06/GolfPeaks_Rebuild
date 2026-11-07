using LSTools;
using UnityEngine;

public class SpriteScroller : MonoBehaviour
{
	[SerializeField]
	private Renderer m_Renderer;

	[SerializeField]
	private Vector2 m_ScrollSpeed;

	[SerializeField]
	[Range(1f, 5f)]
	private float m_TilingModX;

	[SerializeField]
	[Range(1f, 5f)]
	private float m_TilingModY;

	[SerializeField]
	private bool m_UseSineMovement;

	[Conditional("m_UseSineMovement")]
	[SerializeField]
	private Vector2 m_SinMod;

	[SerializeField]
	private bool m_AllowRotation;

	protected Material m_Material;

	protected virtual void Awake()
	{
		FindReferences();
	}

	public void Initialize(ABlock block)
	{
	}

	protected virtual void Update()
	{
		UpdateScroll();
	}

	private void UpdateScroll()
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
