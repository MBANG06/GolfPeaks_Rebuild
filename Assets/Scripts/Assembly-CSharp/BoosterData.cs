using UnityEngine;

[CreateAssetMenu(fileName = "NewBooster", menuName = "GolfPeaks/Booster Data", order = 10)]
public class BoosterData : ScriptableObject
{
	public EBoosterType Type;

	public string NameKey;

	public string DescriptionKey;

	public Sprite Icon;

	public Color AccentColor = Color.white;
}
