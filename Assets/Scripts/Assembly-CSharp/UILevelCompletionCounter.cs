using LSTools;
using TMPro;
using UnityEngine;
using System;using System.Collections.Generic;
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
	}
}
