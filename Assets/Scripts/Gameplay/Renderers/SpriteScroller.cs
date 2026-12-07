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

	public SpriteScroller()
	{
		m_ScrollSpeed = Vector2.one;
		m_TilingModX = 2f;
		m_TilingModY = 2f;
		m_SinMod = Vector2.one;
		m_AllowRotation = true;
	}

	protected virtual void Awake()
	{
		FindReferences();
	}

	public void Initialize(ABlock block)
	{
		if (m_Renderer == null)
		{
			FindReferences();
		}
		if (m_Renderer == null || block == null)
		{
			return;
		}
		Material material = m_Renderer.material;
		m_Material = new Material(material);
		m_Renderer.material = m_Material;
		m_Material.mainTextureScale = new Vector2(1f / m_TilingModX, 1f / m_TilingModY);
		m_Material.mainTextureOffset = new Vector2((float)block.X % m_TilingModX / m_TilingModX, -((float)block.Y % m_TilingModY) / m_TilingModY);
		if (!m_AllowRotation)
		{
			Transform transform = base.transform;
			transform.rotation = Quaternion.Euler(new Vector3(base.transform.eulerAngles.x, 0f, base.transform.eulerAngles.z));
		}
	}

	private void OnDestroy()
	{
		if (m_Material != null)
		{
			Destroy(m_Material);
			m_Material = null;
		}
	}

	protected virtual void Update()
	{
		UpdateScroll();
	}

	protected void UpdateScroll()
	{
		if (m_Material != null)
		{
			Vector2 mainTextureOffset = m_Material.mainTextureOffset;
			float num = Time.deltaTime * m_ScrollSpeed.x * m_TilingModX;
			float num2 = Time.deltaTime * m_ScrollSpeed.y * m_TilingModY;
			if (m_UseSineMovement)
			{
				float num3 = (Mathf.Sin(Time.time * m_SinMod.x) + 1f) * 0.5f;
				float num4 = (1f - Mathf.Sin(Time.time * m_SinMod.y) + 1f) * 0.5f;
				num *= num3;
				num2 *= num4;
			}
			m_Material.mainTextureOffset = new Vector2(mainTextureOffset.x + num, mainTextureOffset.y + num2);
		}
	}

	private void OnValidate()
	{
		FindReferences();
	}

	protected void FindReferences()
	{
		if (m_Renderer == null)
		{
			m_Renderer = GetComponent<Renderer>();
		}
	}
}
