using System;
using UnityEngine;

namespace Agens.Stickers
{
	[Serializable]
	public class StickerPackIcon
	{
		[Serializable]
		public class IconExportSettings
		{
			public Color BackgroundColor;

			[Range(0f, 100f)]
			public int FillPercentage;

			public FilterMode FilterMode;

			public ScaleMode ScaleMode;
		}

		[SerializeField]
		[Header("1024 x 768 px")]
		private Texture2D appStore;

		public IconExportSettings Settings;

		public bool Override;

		[SerializeField]
		[Header("148 x 110 px")]
		private Texture2D messagesiPadPro2;

		[Header("134 x 100 px")]
		[SerializeField]
		private Texture2D messagesiPad2;

		[Header("120 x 90 px")]
		[SerializeField]
		private Texture2D messagesiPhone2;

		[Header("180 x 135 px")]
		[SerializeField]
		private Texture2D messagesiPhone3;

		[Header("54 x 40 px")]
		[SerializeField]
		private Texture2D messagesSmall2;

		[SerializeField]
		[Header("81 x 60 px")]
		private Texture2D messagesSmall3;

		[SerializeField]
		[Header("64 x 48 px")]
		private Texture2D messages2;

		[SerializeField]
		[Header("96 x 72 px")]
		private Texture2D messages3;

		[SerializeField]
		[Header("58 x 58 px")]
		private Texture2D iPhoneSettings2;

		[SerializeField]
		[Header("87 x 87 px")]
		private Texture2D iPhoneSettings3;

		[Header("58 x 58 px")]
		[SerializeField]
		private Texture2D iPadSettings2;

		public StickerIcon[] Icons => null;

		public Texture2D[] Textures => null;

		public Vector2[] Sizes => null;

		public Texture2D AppStore => null;

		public StickerIcon AppStoreIcon => null;

		public Texture2D MessagesIpadPro2 => null;

		public StickerIcon MessagesIpadPro2Icon => null;

		public Texture2D MessagesIpad2 => null;

		public StickerIcon MessagesIpad2Icon => null;

		public Texture2D MessagesiPhone2 => null;

		public StickerIcon MessagesiPhone2Icon => null;

		public Texture2D MessagesiPhone3 => null;

		public StickerIcon MessagesiPhone3Icon => null;

		public Texture2D MessagesSmall2 => null;

		public StickerIcon MessagesSmall2Icon => null;

		public Texture2D MessagesSmall3 => null;

		public StickerIcon MessagesSmall3Icon => null;

		public Texture2D Messages2 => null;

		public StickerIcon Messages2Icon => null;

		public Texture2D Messages3 => null;

		public StickerIcon Messages3Icon => null;

		public Texture2D IPhoneSettings2 => null;

		public StickerIcon IPhoneSettings2Icon => null;

		public Texture2D IPhoneSettings3 => null;

		public StickerIcon IPhoneSettings3Icon => null;

		public Texture2D IPadSettings2 => null;

		public StickerIcon IPadSettings2Icon => null;

		public Texture2D GetDefaultTexture(int width, int height)
		{
			return null;
		}
	}
}
