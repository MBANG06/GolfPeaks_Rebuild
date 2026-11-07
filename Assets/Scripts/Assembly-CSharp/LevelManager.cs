using System.Collections.Generic;
using LSTools;
using UnityEngine;
using System;using System.Linq;using System.Runtime.CompilerServices;using System.Text;
public class LevelManager : AModule
{
	public readonly AEvent<Level> OnLevelLoaded;

	public readonly AEvent OnLevelUnloaded;

	public readonly AEvent<Card> OnCardAdded;

	public readonly AEvent<Card, bool> OnCardRemoved;

	public readonly AEvent<Card> OnCurrentExecutedCardSet;

	public readonly AEvent<UndoData> OnUndoPerformed;

	public readonly AEvent OnUndoStackUpdated;

	[SerializeField]
	private LevelList m_LevelList;

	[SerializeField]
	private BlockList m_BlockList;

	[SerializeField]
	private LevelSelectData m_LevelSelectData;

	[SerializeField]
	[Space]
	private Ball m_BallPrefab;

	[SerializeField]
	private ABlock m_VoidBlockPrefab;

	public int LastAddedCardID;

	private const char NEW_LINE_DELIMITER = '\n';

	private const char COLUMN_DELIMITER = ';';

	private const char ITEM_DELIMITER = ',';

	public const int DEFAULT_CARD_POS = -1;

	public LevelList LevelList 	{
		get
		{
			return m_LevelList;
		}
	}

	public BlockList BlockList 	{
		get
		{
			return m_BlockList;
		}
	}

	public LevelSelectData LevelSelectData 	{
		get
		{
			return m_LevelSelectData;
		}
	}

	public Level CurrentLevel { get; private set; }

	public Card CurrentExecutedCard { get; private set; }

	public List<Card> CurrentCards { get; private set; }

	public Stack<UndoData> CurrentUndoStack { get; private set; }

	public int TotalMoveCountInLevel { get; private set; }

	protected override void HandleInitialization()
	{
	}

	protected override void HandleUninitialization()
	{
		UnloadLevel(isReloading: false);
	}

	public void LoadLevel(LevelData data, bool isReloading)
	{
		if (data != null)
		{
			GenerateLevel(data);
			GenerateCards(data.Cards);
		}
		((AEvent<object>)(object)OnLevelLoaded).Invoke((object)CurrentLevel);
	}

	public void UnloadLevel(bool isReloading, bool forceUnload = false)
	{
		ClearLevel(forceUnload);
		ClearCards(force: true);
		OnLevelUnloaded.Invoke();
	}

	public void SetCurrentLevelCompleted()
	{
	}

	public void AddCard(Card card)
	{
	}

	public void RemoveCard(Card card, bool force)
	{
		if (CurrentExecutedCard == card)
		{
			CurrentExecutedCard = null;
			((AEvent<object>)(object)OnCurrentExecutedCardSet).Invoke((object)null);
		}
		if (((List<object>)(object)CurrentCards).Remove((object)card))
		{
			((AEvent<object, bool>)(object)OnCardRemoved).Invoke((object)card, force);
		}
	}

	public void ClearCards(bool force)
	{
	}

	public void SetCurrentExecutedCard(Card card)
	{
		CurrentExecutedCard = card;
		((AEvent<object>)(object)OnCurrentExecutedCardSet).Invoke((object)card);
	}

	public void AddUndo(UndoData undo)
	{
		int num = TotalMoveCountInLevel + 1;
		TotalMoveCountInLevel = num;
		CurrentUndoStack.Push(undo);
		OnUndoStackUpdated.Invoke();
	}

	public void UndoLastMove()
	{
	}

	public LevelData GetPrevLevel()
	{
		if (m_LevelSelectData != null)
		{
			Level level = CurrentLevel;
			if (CurrentLevel != null && (object)m_LevelSelectData != null)
			{
				return m_LevelSelectData.GetPrevLevel(level.Data);
			}
			return (LevelData)(object)new NullReferenceException();
		}
		return null;
	}

	public LevelData GetNextLevel()
	{
		if (m_LevelSelectData != null)
		{
			Level level = CurrentLevel;
			if (CurrentLevel != null && (object)m_LevelSelectData != null)
			{
				return m_LevelSelectData.GetNextLevel(level.Data);
			}
			return (LevelData)(object)new NullReferenceException();
		}
		return null;
	}

	public LevelData GetNextBaseLevel()
	{
		if (m_LevelSelectData != null)
		{
			Level level = CurrentLevel;
			if (CurrentLevel != null && (object)m_LevelSelectData != null)
			{
				return m_LevelSelectData.GetNextBaseLevel(level.Data);
			}
			return (LevelData)(object)new NullReferenceException();
		}
		return null;
	}

	public WorldData GetNextWorld(WorldData data)
	{
		if (m_LevelSelectData != null && data != null)
		{
			bool flag = data == null;
			bool flag2 = !flag;
			WorldData data2 = data;
			if (!flag2)
			{
				Level level = CurrentLevel;
				if (CurrentLevel == null || (object)m_LevelSelectData == null)
				{
					goto IL_0121;
				}
				WorldData world = m_LevelSelectData.GetWorld(level.Data);
				data2 = world;
			}
			if ((object)m_LevelSelectData != null)
			{
				return m_LevelSelectData.GetNextWorld(data2);
			}
			goto IL_0121;
		}
		return null;
		IL_0121:
		return (WorldData)(object)new NullReferenceException();
	}

	private void GenerateLevel(LevelData levelData)
	{
	}

	private void GenerateCards(string cardData)
	{
	}

	private BlockData[,] ParseLevelData(string levelData)
	{
		return null;
	}

	private void ClearLevel(bool forceClear = false)
	{
	}
}
