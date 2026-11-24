using UnityEngine;
using System;using System.Text;
[CreateAssetMenu(fileName = "NewCreditsData", menuName = "GolfPeaks/New Credits Data", order = 3)]
public class CreditsData : ScriptableObject
{
	public CreditsSection Developers;

	public CreditsSection Music;

	public CreditsSection Sound;

	public CreditsSection Tools;

	public CreditsSection AdditionalProduction;

	public CreditsSection AdditionalArt;

	public CreditsSection PromoArt;

	public LocalizationCreditsSection Localization;

	public CreditsSection Testers;

	public CreditsSection Special;

	public CreditsSection Cats;

	public AssetsCreditsSection Assets;

	public CreditsEntry AndYou;

	public const string ITALICS_START = "<i>";

	public const string ITALICS_END = "</i>";

	public string GetAllCredits()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Developers.GetCredits());
		stringBuilder.Append(Music.GetCredits());
		stringBuilder.Append(Sound.GetCredits());
		stringBuilder.Append(Tools.GetCredits());
		stringBuilder.Append(AdditionalProduction.GetCredits());
		stringBuilder.Append(AdditionalArt.GetCredits());
		stringBuilder.Append(PromoArt.GetCredits());
		stringBuilder.Append(Localization.GetCredits());
		stringBuilder.Append(Testers.GetCredits());
		stringBuilder.Append(Special.GetCredits());
		stringBuilder.Append(Cats.GetCredits());
		stringBuilder.Append(Assets.GetCredits());
		return stringBuilder.ToString();
	}
}
