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

		public Collider2D Collider 		{
			get
			{
				return m_Collider;
			}
		}

		private void Awake()
		{
			GetReferences();
		}

		private void OnCollisionEnter2D(Collision2D collision)
		{
			((AEvent<object>)(object)OnColliderIntersection).Invoke((object)collision);
			((AEvent<object>)(object)OnColliderEntered).Invoke((object)collision);
		}

		private void OnCollisionStay2D(Collision2D collision)
		{
			((AEvent<object>)(object)OnColliderIntersection).Invoke((object)collision);
			((AEvent<object>)(object)OnColliderStayed).Invoke((object)collision);
		}

		private void OnCollisionExit2D(Collision2D collision)
		{
			((AEvent<object>)(object)OnColliderExited).Invoke((object)collision);
		}

		private void OnTriggerEnter2D(Collider2D other)
		{
			((AEvent<object>)(object)OnTriggerIntersection).Invoke((object)other);
			((AEvent<object>)(object)OnTriggerEntered).Invoke((object)other);
		}

		private void OnTriggerStay2D(Collider2D other)
		{
			((AEvent<object>)(object)OnTriggerIntersection).Invoke((object)other);
			((AEvent<object>)(object)OnTriggerStayed).Invoke((object)other);
		}

		private void OnTriggerExit2D(Collider2D other)
		{
			((AEvent<object>)(object)OnTriggerExited).Invoke((object)other);
		}

		private void OnValidate()
		{
			GetReferences();
		}

		private void GetReferences()
		{
		}
	}
}
