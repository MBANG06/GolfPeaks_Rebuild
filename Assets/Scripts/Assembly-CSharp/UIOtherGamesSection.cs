using LSTools;
using UnityEngine;
using System;
public class UIOtherGamesSection : AUIBehaviour
{
	[SerializeField]
	private UIGolfButton m_ImageButton;

	[SerializeField]
	private UIGolfButton m_ActionButton;

	[SerializeField]
	[Space]
	private string m_DefaultURL;

	[SerializeField]
	private string m_SteamURL;

	[SerializeField]
	private string m_AppStoreURL;

	[SerializeField]
	private string m_GooglePlayURL;

	private const string FALLBACK_URL = "https://afterburn.games";

	public override void Initialize()
	{
	}

	private void HandleButtonClicked()
	{
	}
}
