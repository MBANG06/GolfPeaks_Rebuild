using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BoosterDatabase", menuName = "GolfPeaks/Booster Database", order = 11)]
public class BoosterDatabase : ScriptableObject
{
	public const string RESOURCES_PATH = "Data/BoosterDatabase";

	public List<BoosterData> Boosters = new List<BoosterData>();

	public BoosterData GetData(EBoosterType type)
	{
		if (Boosters == null)
		{
			return null;
		}
		for (int i = 0; i < Boosters.Count; i++)
		{
			BoosterData boosterData = Boosters[i];
			if (boosterData != null && boosterData.Type == type)
			{
				return boosterData;
			}
		}
		return null;
	}
}
