using LSTools;
using TMPro;
using UnityEngine;

public class UILevelCompletionCounter : AUIBehaviour
{
	[SerializeField]
	private LevelSelectData m_SelectData;

	[SerializeField]
	private LevelData m_CreditsLevel;

	[SerializeField]
	[Space]
	private TMP_Text m_CompletedLabel;

	[SerializeField]
	private TMP_Text m_TotalLabel;

	public override void Initialize()
	{
		base.Initialize();
		UpdateLevelCompletionCounter();
	}

	private void UpdateLevelCompletionCounter()
	{
		SaveManager save = GolfManager.Instance.Save;
		if (save == null || !(m_SelectData != null))
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < m_SelectData.Worlds.Count; i++)
		{
			WorldData worldData = m_SelectData.Worlds[i];
			if (worldData != null)
			{
				for (int j = 0; j < worldData.Levels.Count; j++)
				{
					LevelData levelData = worldData.Levels[j];
					if (levelData != null)
					{
						num2++;
						if (save.IsLevelCompleted(levelData))
						{
							num++;
						}
					}
				}
			}
		}
		if (m_CreditsLevel != null)
		{
			if (save.IsLevelCompleted(m_CreditsLevel))
			{
				num2++;
				num++;
			}
			else if (num2 == num)
			{
				num2++;
			}
		}
		if ((bool)m_CompletedLabel)
		{
			m_CompletedLabel.text = num.ToString();
		}
		if ((bool)m_TotalLabel)
		{
			m_TotalLabel.text = num2.ToString();
		}
	}
}
