using UnityEngine;

namespace LSTools
{
	public class EventCollider2D : MonoBehaviour
	{
		[SerializeField]
		private Collider2D m_Collider;

		public AEvent<Collision2D> OnColliderIntersection;

		public AEvent<Collision2D> OnColliderEntered;

		public AEvent<Collision2D> OnColliderStayed;

		public AEvent<Collision2D> OnColliderExited;

		public AEvent<Collider2D> OnTriggerIntersection;

		public AEvent<Collider2D> OnTriggerEntered;

		public AEvent<Collider2D> OnTriggerStayed;

		public AEvent<Collider2D> OnTriggerExited;

		public Collider2D Collider => null;

		private void Awake()
		{
		}

		private void OnCollisionEnter2D(Collision2D collision)
		{
		}

		private void OnCollisionStay2D(Collision2D collision)
		{
		}

		private void OnCollisionExit2D(Collision2D collision)
		{
		}

		private void OnTriggerEnter2D(Collider2D other)
		{
		}

		private void OnTriggerStay2D(Collider2D other)
		{
		}

		private void OnTriggerExit2D(Collider2D other)
		{
		}

		private void OnValidate()
		{
		}

		private void GetReferences()
		{
		}
	}
}
