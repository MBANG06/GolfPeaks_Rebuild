using UnityEngine;

namespace LSTools
{
	public static class AComponentPoolFactory
	{
		public static AComponentPool Create(APoolable template, int initialCount = 4, bool spawnAtRootLevel = false)
		{
			GameObject gameObject = new GameObject();
			gameObject.name = template.gameObject.name + " Pool";
			AComponentPool aComponentPool = gameObject.AddComponent<AComponentPool>();
			aComponentPool.Initialize(template, initialCount, spawnAtRootLevel);
			return aComponentPool;
		}
	}
}
