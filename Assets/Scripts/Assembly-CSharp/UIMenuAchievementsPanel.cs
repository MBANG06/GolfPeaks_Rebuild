using System;
using System.Collections;
using System.Collections.Generic;
using LSTools;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIMenuAchievementsPanel : AUIPanel
{
	[SerializeField]
	private RectTransform m_Contents;

	[SerializeField]
	private ScrollRect m_ScrollRect;

	[Header("Header")]
	[SerializeField]
	private TMP_Text m_TotalProgressText;

	[SerializeField]
	private TMP_Text m_HintCountText;

	[SerializeField]
	private TMP_Text m_SkipCountText;

	[SerializeField]
	private RectTransform m_HintPill;

	[SerializeField]
	private RectTransform m_SkipPill;

	[SerializeField]
	private UIGolfButton m_ClaimAllButton;

	[SerializeField]
	private LocalizedTMP_Text m_ClaimAllLabel;

	[Header("List")]
	[SerializeField]
	private Transform m_ItemsDir;

	[SerializeField]
	private UIAchievementItemView m_ItemTemplate;

	[SerializeField]
	private Color m_DefaultAccentColor = new Color(0.29f, 0.56f, 0.44f, 1f);

	private readonly List<UIAchievementItemView> m_ItemViews = new List<UIAchievementItemView>();

	private Coroutine m_HintPunchCoroutine;

	private Coroutine m_SkipPunchCoroutine;

	private int m_LastHintCount = -1;

	private int m_LastSkipCount = -1;

	private const float PUNCH_DURATION = 0.25f;

	private const float PUNCH_SCALE = 1.24f;

	protected override bool m_InitializeVisible => false;

	public RectTransform Contents => m_Contents;

	protected override void Awake()
	{
		base.Awake();
		if (m_ItemTemplate != null)
		{
			m_ItemTemplate.gameObject.SetActive(false);
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		if (m_ItemTemplate != null)
		{
			m_ItemTemplate.gameObject.SetActive(false);
		}
		BuildItemViews();
		if (m_ClaimAllButton != null)
		{
			m_Binder.Bind(m_ClaimAllButton.OnEnter, new Action<UIButton>(HandleClaimAllHoverOrSelect));
			m_Binder.Bind(m_ClaimAllButton.OnSelected, new Action<UIButton>(HandleClaimAllHoverOrSelect));
			m_Binder.Bind(m_ClaimAllButton.OnDown, HandleClaimAllDown);
			m_Binder.Bind(m_ClaimAllButton.OnClicked, HandleClaimAllClicked);
		}
		if (GolfManager.Instance != null)
		{
			if (GolfManager.Instance.Achievements != null)
			{
				m_Binder.Bind(GolfManager.Instance.Achievements.OnAchievementsUpdated, RefreshUI);
			}
			if (GolfManager.Instance.Boosters != null)
			{
				m_Binder.Bind(GolfManager.Instance.Boosters.OnBoosterCountChanged, HandleBoosterCountChanged);
			}
		}
		RefreshInventoryDisplay(allowPunch: false);
	}

	protected override void HandleShow()
	{
		base.HandleShow();
		if (GolfManager.Instance != null && GolfManager.Instance.Achievements != null)
		{
			GolfManager.Instance.Achievements.SyncWithSaveData();
		}
		RefreshUI();
		RefreshInventoryDisplay(allowPunch: false);
		if (m_ScrollRect != null)
		{
			m_ScrollRect.verticalNormalizedPosition = 1f;
		}
		ResetSelection();
	}

	public void ResetSelection()
	{
		if (EventSystem.current == null)
		{
			return;
		}
		if (m_ClaimAllButton != null && m_ClaimAllButton.gameObject.activeInHierarchy && m_ClaimAllButton.IsInteractable())
		{
			EventSystem.current.SetSelectedGameObject(m_ClaimAllButton.gameObject);
			return;
		}
		for (int i = 0; i < m_ItemViews.Count; i++)
		{
			Selectable target = m_ItemViews[i].SelectableTarget;
			if (target != null)
			{
				EventSystem.current.SetSelectedGameObject(target.gameObject);
				return;
			}
		}
		EventSystem.current.SetSelectedGameObject(null);
	}

	private void BuildItemViews()
	{
		if (m_ItemTemplate == null || m_ItemsDir == null || GolfManager.Instance == null || GolfManager.Instance.Achievements == null)
		{
			return;
		}
		IReadOnlyList<AchievementData> list = GolfManager.Instance.Achievements.GetAllAchievements();
		for (int i = 0; i < list.Count; i++)
		{
			UIAchievementItemView view = UnityEngine.Object.Instantiate(m_ItemTemplate, m_ItemsDir);
			view.gameObject.SetActive(true);
			view.Initialize();
			m_Binder.Bind(view.OnClaimRequested, HandleItemClaimRequested);
			m_ItemViews.Add(view);
		}
	}

	public void RefreshUI()
	{
		if (GolfManager.Instance == null || GolfManager.Instance.Achievements == null)
		{
			return;
		}
		AchievementManager achievements = GolfManager.Instance.Achievements;
		IReadOnlyList<AchievementData> all = achievements.GetAllAchievements();
		int total = all.Count;
		int completed = achievements.GetCompletedCount();
		int unclaimed = achievements.GetUnclaimedCount();

		if (m_TotalProgressText != null)
		{
			m_TotalProgressText.text = string.Format("{0} / {1}", completed, total);
		}
		if (m_ClaimAllButton != null)
		{
			bool showClaimAll = unclaimed >= 2;
			m_ClaimAllButton.gameObject.SetActive(showClaimAll);
			m_ClaimAllButton.SetInteractable(showClaimAll);
			if (showClaimAll && m_ClaimAllLabel != null)
			{
				m_ClaimAllLabel.SetText(string.Format("{0} ({1})", LocalizationManager.Localize("menu_achievements_claim_all"), unclaimed), isKey: false);
			}
		}

		for (int i = 0; i < m_ItemViews.Count && i < all.Count; i++)
		{
			AchievementData data = all[i];
			EAchievementState state = achievements.GetState(data.Id);
			achievements.GetProgress(data, out int current, out int target);
			Color accent = ResolveAccentColor(achievements.Database, data);
			m_ItemViews[i].Setup(data, state, current, target, accent);
		}

		SortItemViews();
	}

	private void SortItemViews()
	{
		List<UIAchievementItemView> sorted = new List<UIAchievementItemView>(m_ItemViews);
		sorted.Sort((a, b) =>
		{
			int ga = GetStateGroupOrder(a.State);
			int gb = GetStateGroupOrder(b.State);
			int cmp = ga.CompareTo(gb);
			return cmp != 0 ? cmp : a.SortOrder.CompareTo(b.SortOrder);
		});
		for (int i = 0; i < sorted.Count; i++)
		{
			sorted[i].Transform.SetSiblingIndex(i);
		}
	}

	private static int GetStateGroupOrder(EAchievementState state)
	{
		return state switch
		{
			EAchievementState.UnlockedUnclaimed => 0,
			EAchievementState.Locked => 1,
			_ => 2
		};
	}

	private Color ResolveAccentColor(AchievementDatabase db, AchievementData data)
	{
		if (db != null && data != null)
		{
			if (data.ConditionType == EAchievementConditionType.CompleteWorld)
			{
				WorldData world = db.GetWorldData(data.TargetWorldIndex);
				if (world != null && world.Palette != null)
				{
					return world.Palette.ButtonBackColor;
				}
			}
			else if (data.TargetLevel != null && data.TargetLevel.GetPalette() != null)
			{
				return data.TargetLevel.GetPalette().ButtonBackColor;
			}
		}
		return m_DefaultAccentColor;
	}

	private void HandleItemClaimRequested(string achId)
	{
		if (GolfManager.Instance == null || GolfManager.Instance.Achievements == null)
		{
			return;
		}
		if (GolfManager.Instance.Achievements.TryClaim(achId))
		{
			GolfManager.PlaySFX(ESFXType.WorldComplete);
			RefreshInventoryDisplay(allowPunch: true);
			ResetSelection();
		}
	}

	private void HandleClaimAllHoverOrSelect(UIButton button)
	{
		if (InputManager.GetTouchCount() == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleClaimAllDown()
	{
		GolfManager.PlaySFX(ESFXType.ButtonSelect);
		if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
	}

	private void HandleClaimAllClicked()
	{
		if (GolfManager.Instance == null || GolfManager.Instance.Achievements == null)
		{
			return;
		}
		if (GolfManager.Instance.Achievements.ClaimAll() > 0)
		{
			GolfManager.PlaySFX(ESFXType.WorldComplete);
			RefreshInventoryDisplay(allowPunch: true);
			ResetSelection();
		}
	}

	private void HandleBoosterCountChanged(EBoosterType type, int newCount)
	{
		RefreshInventoryDisplay(allowPunch: IsVisible);
	}

	private void RefreshInventoryDisplay(bool allowPunch)
	{
		BoosterManager boosters = GolfManager.Instance != null ? GolfManager.Instance.Boosters : null;
		if (boosters == null)
		{
			return;
		}
		int hintCount = boosters.GetCount(EBoosterType.Hint);
		int skipCount = boosters.GetCount(EBoosterType.SkipLevel);

		if (m_HintCountText != null)
		{
			m_HintCountText.text = hintCount.ToString();
		}
		if (m_SkipCountText != null)
		{
			m_SkipCountText.text = skipCount.ToString();
		}

		if (allowPunch && m_LastHintCount >= 0 && hintCount > m_LastHintCount && m_HintPill != null)
		{
			StartPunch(ref m_HintPunchCoroutine, m_HintPill);
		}
		if (allowPunch && m_LastSkipCount >= 0 && skipCount > m_LastSkipCount && m_SkipPill != null)
		{
			StartPunch(ref m_SkipPunchCoroutine, m_SkipPill);
		}

		m_LastHintCount = hintCount;
		m_LastSkipCount = skipCount;
	}

	private void StartPunch(ref Coroutine coroutineRef, RectTransform target)
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		if (coroutineRef != null)
		{
			StopCoroutine(coroutineRef);
		}
		target.localScale = Vector3.one;
		coroutineRef = StartCoroutine(Cor_PunchScale(target));
	}

	private IEnumerator Cor_PunchScale(RectTransform target)
	{
		float timer = 0f;
		while (timer < PUNCH_DURATION)
		{
			float t = timer / PUNCH_DURATION;
			float wave = Mathf.Sin(t * Mathf.PI);
			float s = Mathf.Lerp(1f, PUNCH_SCALE, wave);
			target.localScale = new Vector3(s, s, 1f);
			timer += Time.deltaTime;
			yield return null;
		}
		target.localScale = Vector3.one;
	}
}
