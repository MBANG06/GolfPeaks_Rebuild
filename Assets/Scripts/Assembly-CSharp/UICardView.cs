using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Events;
[RequireComponent(typeof(Button))]
public class UICardView : AUIBehaviour, IPointerEnterHandler, IEventSystemHandler, ISelectHandler
{
	[CompilerGenerated]
	private sealed class _003CHandleDelayedInitialization_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UICardView _003C_003E4__this;

		public int extraOffset;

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
		public _003CHandleDelayedInitialization_003Ed__49(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CHandleFlashingInvalidColor_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UICardView _003C_003E4__this;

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
		public _003CHandleFlashingInvalidColor_003Ed__50(int _003C_003E1__state)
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

	public readonly AEvent OnEnter;

	public readonly AEvent OnSelected;

	public readonly AEvent<Card> OnClicked;

	[SerializeField]
	private Button m_Button;

	[SerializeField]
	private Transform m_AirDir;

	[SerializeField]
	private TMP_Text m_AirCounter;

	[SerializeField]
	private Transform m_RollDir;

	[SerializeField]
	private TMP_Text m_RollCounter;

	[Header("Background")]
	[SerializeField]
	private Image m_Background;

	[SerializeField]
	private Image m_BackgroundBall;

	[SerializeField]
	private Image m_Frame;

	[SerializeField]
	private Image m_FrameSelected;

	[SerializeField]
	private UICardViewBGSet m_RollBGSet;

	[SerializeField]
	private UICardViewBGSet m_AirBGSet;

	[SerializeField]
	private UICardViewBGSet m_BothBGSet;

	[Header("Default Colors")]
	[SerializeField]
	private Color m_CardColor;

	[SerializeField]
	private Color m_InvalidColor;

	[SerializeField]
	[Space]
	private CanvasGroup m_ForegroundGroup;

	private Card m_Card;

	private Vector3 m_AnimStartPos;

	private float m_AnimTimer;

	private float m_AnimDuration;

	private Color m_TargetBGColor;

	private Color m_TargetInvalidColor;

	private Coroutine m_InvalidColorFlashCoroutine;

	private new readonly AEventBinder m_Binder;

	private const float ANIMATION_SPEED = 250f;

	private const float ANIMATION_MAX_DURATION = 1f;

	private const float COLOR_FLASH_DURATION = 0.4f;

	private const float VIEW_SPAWN_Y_OFFSET = -200f;

	private const float VIEW_SPAWN_Y_EXTRA_OFFSET = -50f;

	public UICardAnchor Anchor { get; private set; }

	protected override void Awake()
	{
	}

	protected override void Update()
	{
		base.Update();
		if (IsVisible)
		{
			UpdatePosition();
		}
	}

	public void Setup(Card card, UICardAnchor anchor, int cardsAddedThisFrame = 0)
	{
	}

	public void SetPalette(WorldPaletteData palette)
	{
	}

	public void SetSelection(bool set)
	{
	}

	public void UnparentAnchor()
	{
		Transform transform = Anchor.Transform;
		transform.SetParent(null);
	}

	public void FlashInvalidColor()
	{
		if (m_InvalidColorFlashCoroutine != null)
		{
			StopCoroutine(m_InvalidColorFlashCoroutine);
		}
		IEnumerator routine = HandleFlashingInvalidColor();
		Coroutine invalidColorFlashCoroutine = StartCoroutine(routine);
		m_InvalidColorFlashCoroutine = invalidColorFlashCoroutine;
	}

	private void ResetPosition(int extraOffset = 0)
	{
	}

	private void InitializeCounters()
	{
		Card card = m_Card;
		GameObject gameObject = m_AirDir.gameObject;
		int num = default;
		if (card.Air >= 1)
		{
			gameObject.SetActive(value: true);
			Card card2 = m_Card;
			string text = num.ToString();
			m_AirCounter.text = text;
			num = card2.Air;
		}
		else
		{
			gameObject.SetActive(value: false);
			num = 0;
		}
		Card card3 = m_Card;
		GameObject gameObject2 = m_RollDir.gameObject;
		if (card3.Roll >= 1)
		{
			gameObject2.SetActive(value: true);
			string text2 = num.ToString();
			m_RollCounter.text = text2;
		}
		else
		{
			gameObject2.SetActive(value: false);
		}
	}

	private void InitializeBackground()
	{
	}

	private void SetBackgroundSprites(UICardViewBGSet set)
	{
		m_Background.sprite = set.BGSprite;
		m_BackgroundBall.sprite = set.BallSprite;
		m_Frame.sprite = set.FrameSprite;
		m_FrameSelected.sprite = set.FrameSelectedSprite;
	}

	private void SetBackgroundColor(Color col)
	{
	}

	private void UpdatePosition()
	{
	}

	private void HandleAnchorPositionChanged()
	{
	}

	[IteratorStateMachine(typeof(_003CHandleDelayedInitialization_003Ed__49))]
	private IEnumerator HandleDelayedInitialization(int extraOffset = 0)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CHandleFlashingInvalidColor_003Ed__50))]
	private IEnumerator HandleFlashingInvalidColor()
	{
		return null;
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
		OnEnter.Invoke();
	}

	public void OnSelect(BaseEventData eventData)
	{
		OnSelected.Invoke();
	}

	private void HandleButtonClicked()
	{
		((AEvent<object>)(object)OnClicked).Invoke((object)m_Card);
	}

	private void OnValidate()
	{
	}

	private void OnDestroy()
	{
	}

	protected override void FindReferences()
	{
	}
}
