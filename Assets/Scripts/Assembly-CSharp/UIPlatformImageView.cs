using LSTools;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UIPlatformImageView : AUIBehaviour
{
	[SerializeField]
	private Image m_Image;

	[SerializeField]
	[Space]
	private Sprite m_DefaultSprite;

	[SerializeField]
	private Sprite m_SwitchSprite;

	private void Start()
	{
	}

	protected override void FindReferences()
	{
	}
}
