using UnityEngine;

namespace LSTools
{
	public class EventCollider : MonoBehaviour
	{
		[SerializeField]
		private Collider m_Collider;

		public AEvent<Collision> OnColliderIntersection;

		public AEvent<Collision> OnColliderEntered;

		public AEvent<Collision> OnColliderStayed;

		public AEvent<Collision> OnColliderExited;

		public AEvent<Collider> OnTriggerIntersection;

		public AEvent<Collider> OnTriggerEntered;

		public AEvent<Collider> OnTriggerStayed;

		public AEvent<Collider> OnTriggerExited;

		public Collider Collider 		{
			get
			{
				return m_Collider;
			}
		}

		private void Awake()
		{
			GetReferences();
		}

		private void OnCollisionEnter(Collision collision)
		{
			((AEvent<object>)(object)OnColliderIntersection).Invoke((object)collision);
			((AEvent<object>)(object)OnColliderEntered).Invoke((object)collision);
		}

		private void OnCollisionStay(Collision collision)
		{
			((AEvent<object>)(object)OnColliderIntersection).Invoke((object)collision);
			((AEvent<object>)(object)OnColliderStayed).Invoke((object)collision);
		}

		private void OnCollisionExit(Collision collision)
		{
			((AEvent<object>)(object)OnColliderExited).Invoke((object)collision);
		}

		private void OnTriggerEnter(Collider other)
		{
			((AEvent<object>)(object)OnTriggerIntersection).Invoke((object)other);
			((AEvent<object>)(object)OnTriggerEntered).Invoke((object)other);
		}

		private void OnTriggerStay(Collider other)
		{
			((AEvent<object>)(object)OnTriggerIntersection).Invoke((object)other);
			((AEvent<object>)(object)OnTriggerStayed).Invoke((object)other);
		}

		private void OnTriggerExit(Collider other)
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
