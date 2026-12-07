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
		CurrentCards = new List<Card>();
		CurrentUndoStack = new Stack<UndoData>();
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
		OnLevelLoaded.Invoke(CurrentLevel);
	}

	public void UnloadLevel(bool isReloading, bool forceUnload = false)
	{
		ClearLevel(forceUnload);
		ClearCards(force: true);
		OnLevelUnloaded.Invoke();
	}

	public void SetCurrentLevelCompleted()
	{
		if (CurrentLevel != null)
		{
			CurrentLevel.SetCompleted(true);
		}
	}

	public void AddCard(Card card)
	{
		if (CurrentCards.Contains(card))
		{
			return;
		}
		CurrentCards.Add(card);
		OnCardAdded.Invoke(card);
	}

	public void RemoveCard(Card card, bool force)
	{
		if (CurrentExecutedCard == card)
		{
			CurrentExecutedCard = null;
			OnCurrentExecutedCardSet.Invoke(null);
		}
		if (CurrentCards.Remove(card))
		{
			OnCardRemoved.Invoke(card, force);
		}
	}

	public void ClearCards(bool force)
	{
		if (CurrentCards != null)
		{
			Card[] array = new Card[CurrentCards.Count];
			CurrentCards.CopyTo(array);
			for (int i = 0; i < array.Length; i++)
			{
				RemoveCard(array[i], force);
			}
		}
		CurrentExecutedCard = null;
	}

	public void SetCurrentExecutedCard(Card card)
	{
		CurrentExecutedCard = card;
		OnCurrentExecutedCardSet.Invoke(card);
	}

	public void AddUndo(UndoData undo)
	{
		if (CurrentUndoStack == null)
		{
			CurrentUndoStack = new Stack<UndoData>();
		}
		int num = TotalMoveCountInLevel + 1;
		TotalMoveCountInLevel = num;
		CurrentUndoStack.Push(undo);
		OnUndoStackUpdated.Invoke();
	}

	public void UndoLastMove()
	{
		if (CurrentUndoStack == null || CurrentUndoStack.Count < 1 || CurrentLevel == null || CurrentLevel.Ball == null)
		{
			GolfManager.PlaySFX(ESFXType.ButtonInvalid);
			return;
		}
		Ball ball = CurrentLevel.Ball;
		UndoData undoData = CurrentUndoStack.Pop();
		ball.ForcePosition(undoData.PrevPosition, true);
		ball.SetOutOfBounds(false);
		ball.ClearActiveTrails();
		CurrentLevel.Reset();
		AddCard(undoData.Card);
		OnUndoStackUpdated.Invoke();
		OnUndoPerformed.Invoke(undoData);
		GolfManager.PlaySFX(ESFXType.Undo);
	}

	public LevelData GetPrevLevel()
	{
		if (m_LevelSelectData != null && CurrentLevel != null)
		{
			return m_LevelSelectData.GetPrevLevel(CurrentLevel.Data);
		}
		return null;
	}

	public LevelData GetNextLevel()
	{
		if (m_LevelSelectData != null && CurrentLevel != null)
		{
			return m_LevelSelectData.GetNextLevel(CurrentLevel.Data);
		}
		return null;
	}

	public LevelData GetNextBaseLevel()
	{
		if (m_LevelSelectData != null && CurrentLevel != null)
		{
			return m_LevelSelectData.GetNextBaseLevel(CurrentLevel.Data);
		}
		return null;
	}

	public WorldData GetNextWorld(WorldData data)
	{
		if (m_LevelSelectData == null)
		{
			return null;
		}
		if (data == null && CurrentLevel != null)
		{
			data = m_LevelSelectData.GetWorld(CurrentLevel.Data);
		}
		if (data == null)
		{
			return null;
		}
		return m_LevelSelectData.GetNextWorld(data);
	}

	private void GenerateLevel(LevelData levelData)
	{
		BlockData[,] array = ParseLevelData(levelData.Level);
		Level level = new Level();
		level.Blocks = new ABlock[array.GetLength(0), array.GetLength(1)];
		CurrentLevel = level;
		level.Initialize(levelData);
		for (int y = 0; y < level.YSize; y++)
		{
			for (int x = 0; x < level.XSize; x++)
			{
				BlockData blockData = array[x, y];
				ABlock block = UnityEngine.Object.Instantiate(m_BlockList[blockData.Type], Transform);
				block.Initialize(blockData, CurrentLevel);
				CurrentLevel.SetBlock(block, x, y);
			}
		}
		for (int y = 0; y < level.YSize; y++)
		{
			for (int x = 0; x < level.XSize; x++)
			{
				level.Blocks[x, y].SecondInitialization();
			}
		}
		if (m_BallPrefab != null)
		{
			Ball ball = UnityEngine.Object.Instantiate(m_BallPrefab, Transform);
			level.SetBall(ball);
			if (level.Ball == null && ball != null)
			{
				UnityEngine.Object.Destroy(ball.gameObject);
			}
		}
		CurrentUndoStack = new Stack<UndoData>();
		TotalMoveCountInLevel = 0;
	}

	private void GenerateCards(string cardData)
	{
		LastAddedCardID = 0;
		CurrentCards = new List<Card>();
		if (string.IsNullOrEmpty(cardData))
		{
			return;
		}
		string[] array = cardData.Split(';', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(',', StringSplitOptions.None);
			int air = ((array2.Length > 0) ? int.Parse(array2[0]) : 0);
			int roll = ((array2.Length > 1) ? int.Parse(array2[1]) : 0);
			AddCard(new Card(LastAddedCardID++, air, roll));
		}
	}

	private BlockData[,] ParseLevelData(string levelData)
	{
		if (string.IsNullOrEmpty(levelData))
		{
			return new BlockData[0, 0];
		}
		string[] source = levelData.Split('\n', StringSplitOptions.None);
		List<string> list = source.Where((string s) => !string.IsNullOrEmpty(s)).ToList();
		if (list.Count == 0)
		{
			return new BlockData[0, 0];
		}
		string[] array = list[0].Split(';', StringSplitOptions.None);
		int num = (m_BlockList != null && m_BlockList.Blocks != null) ? m_BlockList.Blocks.IndexOf(m_VoidBlockPrefab) : -1;
		if (num < 0)
		{
			num = 0;
		}
		string text = num.ToString();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(text).Append(',').Append(-6).Append(';');
		int num2 = array.Length + 2;
		string value = stringBuilder.ToString();
		stringBuilder.Remove(0, stringBuilder.Length);
		for (int i = 0; i < num2; i++)
		{
			stringBuilder.Append(value);
		}
		string text2 = stringBuilder.ToString();
		list.Insert(0, text2);
		list.Add(text2);
		int num3 = list.Count;
		int num4 = array.Length + 2;
		BlockData[,] array2 = new BlockData[num4, num3];
		for (int j = 0; j < num3; j++)
		{
			string[] array3 = list[j].Split(';', StringSplitOptions.None);
			List<string> list2 = array3.ToList();
			list2.Insert(0, text);
			list2.Add(text);
			int num5 = ((num4 < list2.Count) ? num4 : list2.Count);
			for (int k = 0; k < num5; k++)
			{
				string[] data = list2[k].Split(',', StringSplitOptions.None);
				array2[k, j] = new BlockData(k, j, data);
			}
		}
		return array2;
	}

	private void ClearLevel(bool forceClear = false)
	{
		if (CurrentLevel != null)
		{
			for (int y = 0; y < CurrentLevel.YSize; y++)
			{
				for (int x = 0; x < CurrentLevel.XSize; x++)
				{
					ABlock block = CurrentLevel.Blocks[x, y];
					if (block != null)
					{
						block.Uninitialize();
						GameObject gameObject = block.gameObject;
						if (!forceClear)
						{
							UnityEngine.Object.Destroy(gameObject);
						}
						else
						{
							UnityEngine.Object.DestroyImmediate(gameObject);
						}
					}
				}
			}
			if (CurrentLevel.Ball != null)
			{
				Ball ball = CurrentLevel.Ball;
				ball.Uninitialize();
				GameObject gameObject2 = ball.gameObject;
				if (!forceClear)
				{
					UnityEngine.Object.Destroy(gameObject2);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(gameObject2);
				}
			}
		}
		CurrentLevel = null;
		if (CurrentUndoStack != null)
		{
			CurrentUndoStack.Clear();
		}
	}

	public LevelManager()
	{
		OnLevelLoaded = new AEvent<Level>();
		OnLevelUnloaded = new AEvent();
		OnCardAdded = new AEvent<Card>();
		OnCardRemoved = new AEvent<Card, bool>();
		OnCurrentExecutedCardSet = new AEvent<Card>();
		OnUndoPerformed = new AEvent<UndoData>();
		OnUndoStackUpdated = new AEvent();
	}
}
