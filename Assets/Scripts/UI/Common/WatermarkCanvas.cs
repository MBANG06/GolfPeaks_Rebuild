using TMPro;
using UnityEngine;
using System;
using System.Text;
public class WatermarkCanvas : MonoBehaviour
{
	[SerializeField]
	private TMP_Text m_VersionLabel;

	[SerializeField]
	private GitData VersionData;

	private const string GAME_NAME = "Golf Peaks";

	private const string DEMO_TEXT = " BETA";

	private const string VERSION_FORMAT = " v";

	private const int HASH_LEN = 8;

	private void Awake()
	{
		HideWatermark();
	}

	public void Initialize()
	{
		PrepareVersionLabel();
	}

	public void PrepareVersionLabel()
	{
		HideWatermark();
	}

	private void HideWatermark()
	{
		if (m_VersionLabel != null)
		{
			m_VersionLabel.text = string.Empty;
			m_VersionLabel.gameObject.SetActive(false);
		}
		gameObject.SetActive(false);
	}
}
