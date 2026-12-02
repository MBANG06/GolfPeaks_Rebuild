using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AchievementData
{
	public string Id;

	public string GPGSId;

	public string TitleKey;

	public string DescriptionKey;

	public EAchievementConditionType ConditionType;

	public int TargetWorldIndex;

	public LevelData TargetLevel;

	public string TargetLevelDisplayName;

	public Sprite Icon;

	public List<BoosterReward> Rewards = new List<BoosterReward>();

	public int SortOrder;
}
