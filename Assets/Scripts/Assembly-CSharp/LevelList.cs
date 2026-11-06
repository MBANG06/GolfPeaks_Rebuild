using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelList", menuName = "GolfPeaks/Level List", order = 100)]
public class LevelList : ScriptableObject
{
	public List<LevelData> Levels;

	public LevelData GetLevel(string name)
	{
		return null;
	}
}
