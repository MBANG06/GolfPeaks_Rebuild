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
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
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
	}

	public void FlashInvalid()
	{
	}

	[IteratorStateMachine(typeof(_003CCor_InvalidAnim_003Ed__27))]
	private IEnumerator Cor_InvalidAnim()
	{
		return null;
	}

	private void HandleCardAdded(Card card)
	{
	}

	private void HandleCardRemoved(Card card, bool force)
	{
	}

	private void HandleRemovalAnimationFinished(AUIBehaviour behaviour)
	{
	}

	private void HandleCurrentExecutedCardSet(Card card)
	{
		if (card != null)
		{
			bool flag = ((Dictionary<object, object>)(object)m_CardViews).ContainsKey((object)card);
		}
	}

	private void SortCardViews()
	{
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
	}

	public void ResetCardSelection()
	{
	}

	private void HandleLevelLoaded(Level level)
	{
		WorldPaletteData palette = level.Data.GetPalette();
		if (palette != null)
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
	}
}
