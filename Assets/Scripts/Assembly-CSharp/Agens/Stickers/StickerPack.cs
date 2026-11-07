using System.Collections.Generic;
using UnityEngine;

namespace Agens.Stickers
{
	[CreateAssetMenu(fileName = "StickerPack", menuName = "Sticker Pack")]
	public class StickerPack : ScriptableObject
	{
		[SerializeField]
		[Tooltip("The Display Name of the Sticker Pack")]
		private string title;

		[Tooltip("Bundle identifier postfix. This will come after the parents app bundle identifier.")]
		[SerializeField]
		private string bundleId;

		public SigningSettings Signing;

		public StickerPackIcon Icons;

		[SerializeField]
		[Tooltip("Small: (300px * 300px), 4 sticker a row \nMedium: (408px * 408px), 3 sticker a row \nLarge: (618px * 618px), 2 sticker a row \n")]
		private StickerSize size= StickerSize.Medium;

		public List<Sticker> Stickers;

		public string Title
{			get
			{
				return null;
			}
			set
			{
				title = value;
			}
}
		public string BundleId
{			get
			{
				return null;
			}
			set
			{
				bundleId = value;
			}
}
		public StickerSize Size
{			get
			{
				return size;
			}
			set
			{
				size = value;
			}
}	}
}
