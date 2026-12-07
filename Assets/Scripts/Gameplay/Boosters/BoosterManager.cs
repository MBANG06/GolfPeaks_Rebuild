using System;
using LSTools;
using UnityEngine;

public class BoosterManager
{
	public readonly AEvent<EBoosterType, int> OnBoosterCountChanged = new AEvent<EBoosterType, int>();

	public readonly AEvent OnInventoryUpdated = new AEvent();

	private const string SAVE_KEY_FORMAT = "bst_{0}";

	private readonly SaveManager m_Save;

	private readonly BoosterDatabase m_Database;

	public BoosterDatabase Database => m_Database;

	public BoosterManager(SaveManager save, BoosterDatabase database = null)
	{
		m_Save = save;
		m_Database = database != null ? database : Resources.Load<BoosterDatabase>(BoosterDatabase.RESOURCES_PATH);
	}

	public int GetCount(EBoosterType type)
	{
		if (m_Save == null)
		{
			return 0;
		}
		int value = m_Save.Load(GetSaveKey(type), 0);
		return value < 0 ? 0 : value;
	}

	public bool HasBooster(EBoosterType type, int amount = 1)
	{
		if (amount <= 0)
		{
			return true;
		}
		return GetCount(type) >= amount;
	}

	public void AddBooster(EBoosterType type, int amount, bool notify = true)
	{
		if (m_Save == null || amount <= 0)
		{
			return;
		}
		int newCount = GetCount(type) + amount;
		m_Save.Save<int>(GetSaveKey(type), newCount);
		if (notify)
		{
			OnBoosterCountChanged.Invoke(type, newCount);
			OnInventoryUpdated.Invoke();
		}
	}

	public bool TryConsumeBooster(EBoosterType type, int amount = 1)
	{
		if (m_Save == null || amount <= 0)
		{
			return false;
		}
		int current = GetCount(type);
		if (current < amount)
		{
			return false;
		}
		int newCount = current - amount;
		m_Save.Save<int>(GetSaveKey(type), newCount);
		OnBoosterCountChanged.Invoke(type, newCount);
		OnInventoryUpdated.Invoke();
		return true;
	}

	public void NotifyInventoryChanged()
	{
		Array values = Enum.GetValues(typeof(EBoosterType));
		for (int i = 0; i < values.Length; i++)
		{
			EBoosterType type = (EBoosterType)values.GetValue(i);
			OnBoosterCountChanged.Invoke(type, GetCount(type));
		}
		OnInventoryUpdated.Invoke();
	}

	public BoosterData GetData(EBoosterType type)
	{
		return m_Database != null ? m_Database.GetData(type) : null;
	}

	public static string GetSaveKey(EBoosterType type)
	{
		return string.Format(SAVE_KEY_FORMAT, type.ToString());
	}
}
