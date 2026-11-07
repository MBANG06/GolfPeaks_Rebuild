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
		return null;
	}
}
