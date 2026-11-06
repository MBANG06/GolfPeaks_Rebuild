using System.Collections.Generic;
using LSTools;
using UnityEngine;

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

	public LevelList LevelList => null;

	public BlockList BlockList => null;

	public LevelSelectData LevelSelectData => null;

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
	}

	public void LoadLevel(LevelData data, bool isReloading)
	{
	}

	public void UnloadLevel(bool isReloading, bool forceUnload = false)
	{
	}

	public void SetCurrentLevelCompleted()
	{
	}

	public void AddCard(Card card)
	{
	}

	public void RemoveCard(Card card, bool force)
	{
	}

	public void ClearCards(bool force)
	{
	}

	public void SetCurrentExecutedCard(Card card)
	{
	}

	public void AddUndo(UndoData undo)
	{
	}

	public void UndoLastMove()
	{
	}

	public LevelData GetPrevLevel()
	{
		return null;
	}

	public LevelData GetNextLevel()
	{
		return null;
	}

	public LevelData GetNextBaseLevel()
	{
		return null;
	}

	public WorldData GetNextWorld(WorldData data)
	{
		return null;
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
