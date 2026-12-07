using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using UnityEngine;

public class UIHandPanel : AUIPanel
{
	[CompilerGenerated]
	private sealed class _003CCor_InvalidAnim_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UIHandPanel _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CCor_InvalidAnim_003Ed__27(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			case 0:
				_003C_003E1__state = -1;
				_003Ctimer_003E5__2 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				if (_003Ctimer_003E5__2 >= UIHandPanel.SHAKE_DURATION)
				{
					_003C_003E4__this.m_CardAnchorsDir.localPosition = _003C_003E4__this.m_ShakeInitialPos;
					_003C_003E4__this.m_InvalidCoroutine = null;
					return false;
				}
				break;
			default:
				return false;
			}
			float num = _003C_003E4__this.m_ShakeCurve.Evaluate(_003Ctimer_003E5__2 / UIHandPanel.SHAKE_DURATION);
			Vector3 lossyScale = _003C_003E4__this.RectTransform.lossyScale;
			_003C_003E4__this.m_CardAnchorsDir.localPosition = new Vector3(_003C_003E4__this.m_ShakeInitialPos.x + UIHandPanel.SHAKE_STRENGTH * num * lossyScale.x, _003C_003E4__this.m_ShakeInitialPos.y, _003C_003E4__this.m_ShakeInitialPos.z);
			_003Ctimer_003E5__2 += Time.deltaTime;
			_003C_003E2__current = null;
			_003C_003E1__state = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public readonly AEvent<Card> OnCardClicked;

	[SerializeField]
	private UICardView m_HorizontalCardViewTemplate;

	[SerializeField]
	private UICardView m_VerticalCardViewTemplate;

	[SerializeField]
	private RectTransform m_CardViewsDir;

	[SerializeField]
	private UIGameInputView m_GamepadInputView;

	[SerializeField]
	private UICardAnchor m_CardAnchorTemplate;

	[SerializeField]
	private RectTransform m_CardAnchorsDir;

	[SerializeField]
	private AnimationCurve m_ShakeCurve;

	private LevelManager m_LevelMgr;

	private int m_CardsAddedThisFrame;

	[NonSerialized]
	private Card.CardSorter m_CardSorter;

	private Dictionary<Card, UICardView> m_CardViews;

	[NonSerialized]
	private Vector3 m_ShakeInitialPos;

	private Coroutine m_InvalidCoroutine;

	private const float SHAKE_DURATION = 0.6f;

	private const float SHAKE_STRENGTH = 25f;

	public UICardView SelectedCard { get; private set; }

	public List<Card> SortedCards { get; private set; }

	private void LateUpdate()
	{
		m_CardsAddedThisFrame = 0;
	}

	public override void Initialize()
	{
		base.Initialize();
		SortedCards = new List<Card>();
		m_CardAnchorTemplate.gameObject.SetActive(false);
		m_HorizontalCardViewTemplate.gameObject.SetActive(false);
		m_VerticalCardViewTemplate.gameObject.SetActive(false);
		ResetCardSelection();
		m_LevelMgr = GolfManager.Instance.Game.LevelMgr;
		m_Binder.Bind(m_LevelMgr.OnCardAdded, HandleCardAdded);
		m_Binder.Bind(m_LevelMgr.OnCardRemoved, HandleCardRemoved);
		m_Binder.Bind(m_LevelMgr.OnCurrentExecutedCardSet, HandleCurrentExecutedCardSet);
		m_Binder.Bind(m_LevelMgr.OnLevelLoaded, HandleLevelLoaded);
		m_ShakeInitialPos = m_CardAnchorsDir.localPosition;
		if (m_GamepadInputView != null)
		{
			m_GamepadInputView.Initialize();
		}
	}

	public void FlashInvalid()
	{
		if (SortedCards.Count >= 1)
		{
			if (m_InvalidCoroutine != null)
			{
				StopCoroutine(m_InvalidCoroutine);
			}
			m_InvalidCoroutine = StartCoroutine(Cor_InvalidAnim());
			GolfManager.PlaySFX(ESFXType.CardInvalid);
		}
	}

	[IteratorStateMachine(typeof(_003CCor_InvalidAnim_003Ed__27))]
	private IEnumerator Cor_InvalidAnim()
	{
		return new _003CCor_InvalidAnim_003Ed__27(0)
		{
			_003C_003E4__this = this
		};
	}

	private void HandleCardAdded(Card card)
	{
		UICardAnchor anchor = UnityEngine.Object.Instantiate(m_CardAnchorTemplate, m_CardAnchorsDir);
		anchor.gameObject.SetActive(true);
		anchor.ResetSelection();
		UICardView template = (GolfManager.Instance.IsHorizontal ? m_HorizontalCardViewTemplate : m_VerticalCardViewTemplate);
		UICardView view = UnityEngine.Object.Instantiate(template, m_CardViewsDir);
		view.gameObject.SetActive(true);
		view.Initialize();
		view.Setup(card, anchor, m_CardsAddedThisFrame);
		m_Binder.Bind(view.OnEnter, HandleCardSelected);
		m_Binder.Bind(view.OnSelected, HandleCardSelected);
		m_Binder.Bind(view.OnClicked, HandleCardClicked);
		if (m_LevelMgr.CurrentLevel != null)
		{
			view.SetPalette(m_LevelMgr.CurrentLevel.Data.GetPalette());
		}
		m_CardsAddedThisFrame++;
		m_CardViews.Add(card, view);
		SortCardViews();
	}

	private void HandleCardRemoved(Card card, bool force)
	{
		if (!m_CardViews.ContainsKey(card))
		{
			return;
		}
		UICardView uICardView = m_CardViews[card];
		if (!(uICardView != null))
		{
			return;
		}
		m_Binder.Unbind(uICardView.OnClicked, HandleCardClicked);
		m_Binder.Unbind(uICardView.OnSelected, HandleCardSelected);
		m_Binder.Unbind(uICardView.OnEnter, HandleCardSelected);
		m_CardViews.Remove(card);
		uICardView.UnparentAnchor();
		uICardView.Anchor.SetDespawn();
		SortCardViews();
		if (force)
		{
			HandleRemovalAnimationFinished(uICardView);
			return;
		}
		m_Binder.Bind(uICardView.OnHidden, HandleRemovalAnimationFinished);
		uICardView.Hide(false, true);
		GolfManager.PlaySFX(ESFXType.CardRemove);
	}

	private void HandleRemovalAnimationFinished(AUIBehaviour behaviour)
	{
		if (!(behaviour is UICardView uICardView))
		{
			return;
		}
		if (uICardView.Anchor != null)
		{
			UnityEngine.Object.Destroy(uICardView.Anchor.gameObject);
		}
		UnityEngine.Object.Destroy(uICardView.gameObject);
	}

	private void HandleCurrentExecutedCardSet(Card card)
	{
		if (card != null)
		{
			m_CardViews.ContainsKey(card);
		}
	}

	private void SortCardViews()
	{
		SortedCards = new List<Card>(m_LevelMgr.CurrentCards);
		SortedCards.Sort(m_CardSorter);
		for (int i = 0; i < SortedCards.Count; i++)
		{
			UICardView view = m_CardViews[SortedCards[i]];
			SetCardViewAnchorIndex(view, i);
		}
		if (m_GamepadInputView != null)
		{
			m_GamepadInputView.SetInteractable(m_CardViews.Count > 1);
		}
	}

	private void SetCardViewAnchorIndex(UICardView view, int i)
	{
		if (view != null)
		{
			Transform transform = view.Transform;
			transform.SetSiblingIndex(i);
			Transform transform2 = view.Anchor.Transform;
			transform2.SetSiblingIndex(i);
		}
	}

	public void SelectCard(Card target, bool skipSFX = false)
	{
		if (target == null)
		{
			ResetCardSelection();
			return;
		}
		foreach (Card sortedCard in SortedCards)
		{
			if (sortedCard == null)
			{
				continue;
			}
			UICardView uICardView = m_CardViews[sortedCard];
			if (!(uICardView != null))
			{
				continue;
			}
			bool set = sortedCard.Id == target.Id;
			uICardView.SetSelection(set);
			uICardView.Anchor.SetSelection(set);
			if (set)
			{
				SelectedCard = uICardView;
				if (!skipSFX)
				{
					GolfManager.PlaySFX(ESFXType.CardClick);
				}
			}
		}
	}

	public void ResetCardSelection()
	{
		foreach (Card sortedCard in SortedCards)
		{
			if (sortedCard == null)
			{
				continue;
			}
			UICardView uICardView = m_CardViews[sortedCard];
			uICardView.SetSelection(false);
			uICardView.Anchor.ResetSelection();
		}
		SelectedCard = null;
	}

	public void SetHintCard(Card target)
	{
		foreach (KeyValuePair<Card, UICardView> kvp in m_CardViews)
		{
			if (kvp.Value != null)
			{
				bool isTarget = target != null && kvp.Key != null && kvp.Key.Id == target.Id;
				kvp.Value.SetHintHighlight(isTarget);
			}
		}
	}

	public void ClearHintCard()
	{
		SetHintCard(null);
	}

	private void HandleLevelLoaded(Level level)
	{
		if (level == null || level.Data == null)
		{
			return;
		}
		WorldPaletteData palette = level.Data.GetPalette();
		if (palette != null && m_GamepadInputView != null)
		{
			m_GamepadInputView.SetPalette(palette);
		}
	}

	private void HandleCardSelected()
	{
		if (InputManager.GetTouchCount() == 0)
		{
			GolfManager.PlaySFX(ESFXType.CardSelect);
		}
	}

	private void HandleCardClicked(Card card)
	{
		if (card == null)
		{
			return;
		}
		if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
		OnCardClicked.Invoke(card);
	}

	public UIHandPanel()
	{
		OnCardClicked = new AEvent<Card>();
		m_CardSorter = new Card.CardSorter();
		m_CardViews = new Dictionary<Card, UICardView>();
	}
}
