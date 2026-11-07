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

		public Texture2D AppStore 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return appStore;
				}
				return GetDefaultTexture(1024, 768);
			}
		}

		public StickerIcon AppStoreIcon => null;

		public Texture2D MessagesIpadPro2 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return messagesiPadPro2;
				}
				return GetDefaultTexture(148, 110);
			}
		}

		public StickerIcon MessagesIpadPro2Icon => null;

		public Texture2D MessagesIpad2 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return messagesiPad2;
				}
				return GetDefaultTexture(134, 100);
			}
		}

		public StickerIcon MessagesIpad2Icon => null;

		public Texture2D MessagesiPhone2 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return messagesiPhone2;
				}
				return GetDefaultTexture(120, 90);
			}
		}

		public StickerIcon MessagesiPhone2Icon => null;

		public Texture2D MessagesiPhone3 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return messagesiPhone3;
				}
				return GetDefaultTexture(180, 135);
			}
		}

		public StickerIcon MessagesiPhone3Icon => null;

		public Texture2D MessagesSmall2 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return messagesSmall2;
				}
				return GetDefaultTexture(54, 40);
			}
		}

		public StickerIcon MessagesSmall2Icon => null;

		public Texture2D MessagesSmall3 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return messagesSmall3;
				}
				return GetDefaultTexture(81, 60);
			}
		}

		public StickerIcon MessagesSmall3Icon => null;

		public Texture2D Messages2 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return messages2;
				}
				return GetDefaultTexture(64, 48);
			}
		}

		public StickerIcon Messages2Icon => null;

		public Texture2D Messages3 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return messages3;
				}
				return GetDefaultTexture(96, 72);
			}
		}

		public StickerIcon Messages3Icon => null;

		public Texture2D IPhoneSettings2 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return iPhoneSettings2;
				}
				return GetDefaultTexture(58, 58);
			}
		}

		public StickerIcon IPhoneSettings2Icon => null;

		public Texture2D IPhoneSettings3 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return iPhoneSettings3;
				}
				return GetDefaultTexture(87, 87);
			}
		}

		public StickerIcon IPhoneSettings3Icon => null;

		public Texture2D IPadSettings2 		{
			get
			{
				if (~(Override ? 1u : 0u) == 0)
				{
					return iPadSettings2;
				}
				return GetDefaultTexture(58, 58);
			}
		}

		public StickerIcon IPadSettings2Icon => null;

		public Texture2D GetDefaultTexture(int width, int height)
		{
			return null;
		}
	}
}
