using LSTools;
using UnityEngine;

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
		base.Initialize();
		m_ImageButton.Initialize();
		m_ActionButton.Initialize();
		m_Binder.Bind(m_ImageButton.OnClicked, HandleButtonClicked);
		m_Binder.Bind(m_ActionButton.OnClicked, HandleButtonClicked);
	}

	private void HandleButtonClicked()
	{
		string url = FALLBACK_URL;
		if (m_GooglePlayURL != string.Empty)
		{
			url = m_GooglePlayURL;
		}
		else if (m_DefaultURL != string.Empty)
		{
			url = m_DefaultURL;
		}
		Application.OpenURL(url);
	}
}
