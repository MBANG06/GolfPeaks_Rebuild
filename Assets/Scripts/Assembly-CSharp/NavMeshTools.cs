using UnityEngine;
using UnityEngine.AI;
public static class NavMeshTools
{
	public static Vector3 GetRandomNavmeshPointInRadius(Vector3 origin, float radius)
	{
		return GetNavmeshPoint(origin + Random.insideUnitSphere * radius, radius);
	}

	public static Vector3 GetNavmeshPoint(Vector3 origin, float maxRadius = 1000f)
	{
		NavMeshHit hit = default(NavMeshHit);
		Vector3 result = Vector3.zero;
		if (NavMesh.SamplePosition(origin, out hit, maxRadius, 1))
		{
			result = hit.position;
		}
		return result;
	}
}