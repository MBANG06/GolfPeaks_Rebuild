using UnityEngine;

namespace GolfEditor
{
	public class TileElement : MonoBehaviour
	{
		public new MeshRenderer renderer;

		public GameObject directionObj;

		public int level;

		public TileRoot root;

		public int typeId => (root != null) ? root.typeId : 0;

		public Vector2 location => (root != null) ? root.location : Vector2.zero;

		public int height => (root != null) ? root.currentHeight : 0;

		public Material material
		{
			get
			{
				return (renderer != null) ? renderer.sharedMaterial : null;
			}
			set
			{
				if (renderer != null)
				{
					renderer.sharedMaterial = value;
				}
			}
		}
	}
}
