using System;
using System.Collections.Generic;
using LSTools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIAchievementItemView : AUIBehaviour
{
	[Serializable]
	public class RewardChip
	{
		public GameObject Root;

		public Image Icon;

		public TMP_Text AmountText;
	}

	public readonly AEvent<string> OnClaimRequested = new AEvent<string>();

	public readonly AEvent<UIAchievementItemView> OnClaimSelected = new AEvent<UIAchievementItemView>();

	[SerializeField]
	private Image m_CardBackground;

	[SerializeField]
	private Image m_AccentStrip;

	[SerializeField]
	private Image m_IconImage;

	[SerializeField]
	private LocalizedTMP_Text m_TitleText;

	[SerializeField]
	private LocalizedTMP_Text m_DescText;

	[SerializeField]
	private Image m_ProgressFill;

	[SerializeField]
	private TMP_Text m_ProgressText;

	[SerializeField]
	private RectTransform m_RewardsContainer;

	[SerializeField]
	private GameObject m_RewardChipTemplate;

	[SerializeField]
	private UIGolfButton m_ClaimButton;

	[SerializeField]
	private LocalizedTMP_Text m_ClaimButtonLabel;

	[SerializeField]
	private GameObject m_LockedBadge;

	[SerializeField]
	private LocalizedTMP_Text m_LockedBadgeLabel;

	[SerializeField]
	private GameObject m_ClaimedBadge;

	[SerializeField]
	private LocalizedTMP_Text m_ClaimedBadgeLabel;

	[Header("White-Card Palette (Golf Peaks Style)")]
	[SerializeField]
	private Color m_LockedCardColor = Color.white;

	[SerializeField]
	private Color m_ReadyCardColor = Color.white;

	[SerializeField]
	private Color m_ClaimedCardColor = new Color(0.94f, 0.96f, 0.96f, 1f);

	[SerializeField]
	private Color m_ReadyAccentColor = new Color(0.949f, 0.722f, 0.180f, 1f);

	[SerializeField]
	private Color m_LockedAccentColor = new Color(0.086f, 0.486f, 0.545f, 1f);

	[SerializeField]
	private Color m_ClaimedAccentColor = new Color(0.604f, 0.690f, 0.698f, 1f);

	[SerializeField]
	private Color m_TitleColor = new Color(0.047f, 0.345f, 0.388f, 1f);

	[SerializeField]
	private Color m_DescColor = new Color(0.161f, 0.353f, 0.384f, 1f);

	private readonly List<RewardChip> m_RewardChips = new List<RewardChip>();

	private string m_AchievementId;

	private EAchievementState m_State;

	public string AchievementId => m_AchievementId;

	public EAchievementState State => m_State;

	public int SortOrder { get; private set; }

	public Selectable SelectableTarget => (m_ClaimButton != null && m_ClaimButton.gameObject.activeInHierarchy) ? m_ClaimButton.Button : null;

	protected override void Awake()
	{
		base.Awake();
		if (m_RewardChipTemplate != null)
		{
			m_RewardChipTemplate.SetActive(false);
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		if (m_RewardChipTemplate != null)
		{
			m_RewardChipTemplate.SetActive(false);
		}
		if (m_ClaimButton != null)
		{
			m_Binder.Bind(m_ClaimButton.OnEnter, new Action<UIButton>(HandleClaimEnter));
			m_Binder.Bind(m_ClaimButton.OnSelected, new Action<UIButton>(HandleClaimSelected));
			m_Binder.Bind(m_ClaimButton.OnDown, HandleClaimDown);
			m_Binder.Bind(m_ClaimButton.OnClicked, HandleClaimClicked);
		}
	}

	public void Setup(AchievementData data, EAchievementState state, int current, int target)
	{
		if (data == null)
		{
			return;
		}
		m_AchievementId = data.Id;
		m_State = state;
		SortOrder = data.SortOrder;

		Color stateAccent = ResolveStateAccent(state);

		if (m_TitleText != null)
		{
			m_TitleText.SetKey(data.TitleKey);
			TMP_Text t = m_TitleText.GetComponent<TMP_Text>();
			if (t != null) t.color = m_TitleColor;
		}
		if (m_DescText != null)
		{
			m_DescText.SetKey(data.DescriptionKey);
			TMP_Text t = m_DescText.GetComponent<TMP_Text>();
			if (t != null) t.color = m_DescColor;
		}
		if (m_IconImage != null && data.Icon != null)
		{
			m_IconImage.sprite = data.Icon;
			m_IconImage.color = state == EAchievementState.Locked
				? new Color(stateAccent.r, stateAccent.g, stateAccent.b, 0.70f)
				: stateAccent;
		}
		if (m_AccentStrip != null)
		{
			m_AccentStrip.color = stateAccent;
		}

		int clampedTarget = target > 0 ? target : 1;
		int clampedCurrent = Mathf.Clamp(current, 0, clampedTarget);
		float ratio = (float)clampedCurrent / clampedTarget;

		if (m_ProgressFill != null)
		{
			m_ProgressFill.fillAmount = ratio;
			m_ProgressFill.color = stateAccent;
		}
		if (m_ProgressText != null)
		{
			m_ProgressText.text = string.Format("{0}/{1}", clampedCurrent, clampedTarget);
			m_ProgressText.color = m_LockedAccentColor;
		}

		UpdateRewards(data.Rewards);
		ApplyStateVisuals(state);
	}

	private Color ResolveStateAccent(EAchievementState state)
	{
		return state switch
		{
			EAchievementState.UnlockedUnclaimed => m_ReadyAccentColor,
			EAchievementState.Claimed => m_ClaimedAccentColor,
			_ => m_LockedAccentColor
		};
	}

	private void UpdateRewards(List<BoosterReward> rewards)
	{
		if (m_RewardsContainer == null || m_RewardChipTemplate == null)
		{
			return;
		}
		int needed = rewards != null ? rewards.Count : 0;
		BoosterManager boosters = GolfManager.Instance != null ? GolfManager.Instance.Boosters : null;

		while (m_RewardChips.Count < needed)
		{
			GameObject obj = UnityEngine.Object.Instantiate(m_RewardChipTemplate, m_RewardsContainer);
			RewardChip chip = new RewardChip
			{
				Root = obj,
				Icon = obj.transform.Find("Icon")?.GetComponent<Image>(),
				AmountText = obj.transform.Find("Amount")?.GetComponent<TMP_Text>()
			};
			m_RewardChips.Add(chip);
		}

		for (int i = 0; i < m_RewardChips.Count; i++)
		{
			RewardChip chip = m_RewardChips[i];
			if (i >= needed)
			{
				chip.Root.SetActive(false);
				continue;
			}
			BoosterReward reward = rewards[i];
			chip.Root.SetActive(true);
			BoosterData boosterData = boosters != null ? boosters.GetData(reward.Type) : null;
			if (chip.Icon != null && boosterData != null)
			{
				if (boosterData.Icon != null)
				{
					chip.Icon.sprite = boosterData.Icon;
				}
				chip.Icon.color = boosterData.AccentColor;
			}
			if (chip.AmountText != null)
			{
				chip.AmountText.text = string.Format("+{0}", reward.Amount);
				chip.AmountText.color = m_TitleColor;
			}
		}
	}

	private void ApplyStateVisuals(EAchievementState state)
	{
		if (m_CardBackground != null)
		{
			m_CardBackground.color = state switch
			{
				EAchievementState.UnlockedUnclaimed => m_ReadyCardColor,
				EAchievementState.Claimed => m_ClaimedCardColor,
				_ => m_LockedCardColor
			};
		}

		if (m_ClaimButton != null)
		{
			bool showClaim = state == EAchievementState.UnlockedUnclaimed;
			m_ClaimButton.gameObject.SetActive(showClaim);
			m_ClaimButton.SetInteractable(showClaim);
			if (showClaim && m_ClaimButtonLabel != null)
			{
				m_ClaimButtonLabel.SetKey("menu_achievements_claim");
			}
		}

		if (m_LockedBadge != null)
		{
			bool showLocked = state == EAchievementState.Locked;
			m_LockedBadge.SetActive(showLocked);
			if (showLocked && m_LockedBadgeLabel != null)
			{
				m_LockedBadgeLabel.SetKey("menu_achievements_locked");
			}
		}

		if (m_ClaimedBadge != null)
		{
			bool showClaimed = state == EAchievementState.Claimed;
			m_ClaimedBadge.SetActive(showClaimed);
			if (showClaimed && m_ClaimedBadgeLabel != null)
			{
				m_ClaimedBadgeLabel.SetKey("menu_achievements_claimed");
			}
		}

		if (m_Group != null)
		{
			m_Group.alpha = state switch
			{
				EAchievementState.UnlockedUnclaimed => 1f,
				EAchievementState.Claimed => 0.72f,
				_ => 0.92f
			};
		}
	}

	private void HandleClaimEnter(UIButton button)
	{
		if (InputManager.GetTouchCount() == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleClaimSelected(UIButton button)
	{
		if (InputManager.GetTouchCount() == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
		OnClaimSelected.Invoke(this);
	}

	private void HandleClaimDown()
	{
		if (m_State == EAchievementState.UnlockedUnclaimed)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
			if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
			{
				GolfManager.Instance.Vibrations.Selection();
			}
		}
	}

	private void HandleClaimClicked()
	{
		if (m_State == EAchievementState.UnlockedUnclaimed && !string.IsNullOrEmpty(m_AchievementId))
		{
			GolfManager.PlaySFX(ESFXType.ButtonClick);
			OnClaimRequested.Invoke(m_AchievementId);
		}
	}

	private void OnDestroy()
	{
		m_Binder.Unbind();
	}
}
