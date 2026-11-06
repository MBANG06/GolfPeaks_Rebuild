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

		public Collider Collider => null;

		private void Awake()
		{
		}

		private void OnCollisionEnter(Collision collision)
		{
		}

		private void OnCollisionStay(Collision collision)
		{
		}

		private void OnCollisionExit(Collision collision)
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerStay(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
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
