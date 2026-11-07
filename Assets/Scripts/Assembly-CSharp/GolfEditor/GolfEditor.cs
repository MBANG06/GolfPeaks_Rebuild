using System.Collections.Generic;
using UnityEngine;
using System;using System.Runtime.CompilerServices;using System.Text;
namespace GolfEditor
{
	public class GolfEditor : MonoBehaviour
	{
		public Vector2 gridSize;

		public int maxHeight;

		public int maxDepth;

		public ABlock startingType;

		public string levelString;

		public string cardString;

		public GameObject tilePrefab;

		public List<TileElement> elements;

		public BlockList blockList;

		public List<Card> cards;

		public int height 		{
			get
			{
				int num = maxDepth - maxHeight;
				if (maxDepth < maxHeight)
				{
					return -num;
				}
				return num;
			}
		}

		public string CardsToString => null;

		[ExecuteInEditMode]
		public void DestroyGrid()
		{
		}

		public void RebuildGrid(ABlock block)
		{
			BlockList blockList = this.blockList;
			if (((List<object>)(object)blockList.Blocks).Contains((object)block))
			{
				BlockList blockList2 = this.blockList;
				int defaultType = ((List<object>)(object)blockList2.Blocks).IndexOf((object)block);
				RebuildGrid(defaultType);
			}
		}

		public void RebuildGrid(int defaultType = 0)
		{
		}

		public void OnDrawGizmosSelected()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
