using UnityEngine;
using System;
namespace GolfEditor
{
	public class TileElement : MonoBehaviour
	{
		public MeshRenderer renderer;

		public GameObject directionObj;

		public int level;

		public TileRoot root;

		public int typeId 		=> 0;
		public Vector2 location 		=> default;
		public int height 		=> 0;
		public Material material
{			get
			{
				if ((object)renderer != null)
				{
					return renderer.material;
				}
				return (Material)(object)new NullReferenceException();
			}
			set
			{
				renderer.material = value;
			}
}	}
}
