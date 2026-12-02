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
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E4__this.ResetPosition(extraOffset);
				return false;
			}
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
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctimer_003E5__2 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				if (_003Ctimer_003E5__2 >= COLOR_FLASH_DURATION)
				{
					_003C_003E4__this.SetBackgroundColor(_003C_003E4__this.m_TargetBGColor);
					_003C_003E4__this.m_InvalidColorFlashCoroutine = null;
					return false;
				}
				break;
			}
			float num = Mathf.Clamp01(Mathf.Sin(_003Ctimer_003E5__2 / COLOR_FLASH_DURATION * Mathf.PI));
			_003C_003E4__this.SetBackgroundColor(Color.Lerp(_003C_003E4__this.m_TargetBGColor, _003C_003E4__this.m_TargetInvalidColor, num));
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

	private Coroutine m_HintPulseCoroutine;

	private new readonly AEventBinder m_Binder;

	private const float ANIMATION_SPEED = 250f;

	private const float ANIMATION_MAX_DURATION = 1f;

	private const float COLOR_FLASH_DURATION = 0.4f;

	private const float VIEW_SPAWN_Y_OFFSET = -200f;

	private const float VIEW_SPAWN_Y_EXTRA_OFFSET = -50f;

	public UICardAnchor Anchor { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (m_Button != null)
		{
			m_Button.onClick.AddListener(HandleButtonClicked);
		}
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
		Anchor = anchor;
		m_Card = card;
		m_Binder.Bind(anchor.OnPositionChanged, HandleAnchorPositionChanged);
		ResetPosition(cardsAddedThisFrame);
		InitializeCounters();
		InitializeBackground();
		SetSelection(false);
		StartCoroutine(HandleDelayedInitialization(cardsAddedThisFrame));
	}

	public void SetPalette(WorldPaletteData palette)
	{
		if (palette != null)
		{
			m_TargetBGColor = palette.CardColor;
			m_TargetInvalidColor = palette.CardInvalidColor;
			SetBackgroundColor(m_TargetBGColor);
			m_Frame.color = palette.CardFrameColor;
		}
	}

	public void SetSelection(bool set)
	{
		m_Frame.gameObject.SetActive(!set);
		m_FrameSelected.gameObject.SetActive(set);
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

	public void SetHintHighlight(bool active)
	{
		if (m_HintPulseCoroutine != null)
		{
			StopCoroutine(m_HintPulseCoroutine);
			m_HintPulseCoroutine = null;
		}
		if (!active)
		{
			Transform.localScale = Vector3.one;
			return;
		}
		if (gameObject.activeInHierarchy)
		{
			m_HintPulseCoroutine = StartCoroutine(Cor_HintPulse());
		}
	}

	private IEnumerator Cor_HintPulse()
	{
		while (true)
		{
			float s = 1f + 0.06f * (0.5f + 0.5f * Mathf.Sin(Time.time * 5.5f));
			Transform.localScale = new Vector3(s, s, 1f);
			yield return null;
		}
	}

	private void OnDisable()
	{
		if (m_HintPulseCoroutine != null)
		{
			StopCoroutine(m_HintPulseCoroutine);
			m_HintPulseCoroutine = null;
		}
		Transform.localScale = Vector3.one;
	}

	private void ResetPosition(int extraOffset = 0)
	{
		Vector3 position = Anchor.GetPosition();
		Transform.position = new Vector3(position.x, position.y + VIEW_SPAWN_Y_OFFSET + VIEW_SPAWN_Y_EXTRA_OFFSET * (float)extraOffset, position.z);
		m_AnimStartPos = Transform.position;
	}

	private void InitializeCounters()
	{
		if (m_Card.Air >= 1)
		{
			m_AirDir.gameObject.SetActive(true);
			m_AirCounter.text = m_Card.Air.ToString();
		}
		else
		{
			m_AirDir.gameObject.SetActive(false);
		}
		if (m_Card.Roll >= 1)
		{
			m_RollDir.gameObject.SetActive(true);
			m_RollCounter.text = m_Card.Roll.ToString();
		}
		else
		{
			m_RollDir.gameObject.SetActive(false);
		}
	}

	private void InitializeBackground()
	{
		UICardViewBGSet set;
		if (m_Card.Roll < 1)
		{
			set = m_AirBGSet;
		}
		else if (m_Card.Air < 1)
		{
			set = m_RollBGSet;
		}
		else
		{
			set = m_BothBGSet;
		}
		SetBackgroundSprites(set);
		m_TargetBGColor = m_CardColor;
		SetBackgroundColor(m_CardColor);
		m_TargetInvalidColor = m_InvalidColor;
		m_Frame.gameObject.SetActive(true);
		m_FrameSelected.gameObject.SetActive(false);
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
		m_Background.color = col;
		m_BackgroundBall.color = col;
		m_Frame.color = col;
	}

	private void UpdatePosition()
	{
		if (Anchor == null)
		{
			return;
		}
		Vector3 position = Anchor.GetPosition();
		Vector3 vector = Transform.position - position;
		if (vector.sqrMagnitude < 1E-10f)
		{
			return;
		}
		m_AnimTimer += Time.deltaTime;
		float t = Anchor.MovementCurve.Evaluate(m_AnimTimer / m_AnimDuration);
		Transform.position = m_AnimStartPos + (position - m_AnimStartPos) * t;
	}

	private void HandleAnchorPositionChanged()
	{
		m_AnimStartPos = Transform.position;
		m_AnimTimer = 0f;
		Vector3 position = Transform.position;
		Vector3 position2 = Anchor.GetPosition();
		m_AnimDuration = Mathf.Clamp(Vector3.Distance(position, position2) / ANIMATION_SPEED, 0.01f, ANIMATION_MAX_DURATION);
	}

	[IteratorStateMachine(typeof(_003CHandleDelayedInitialization_003Ed__49))]
	private IEnumerator HandleDelayedInitialization(int extraOffset = 0)
	{
		return new _003CHandleDelayedInitialization_003Ed__49(0)
		{
			_003C_003E4__this = this,
			extraOffset = extraOffset
		};
	}

	[IteratorStateMachine(typeof(_003CHandleFlashingInvalidColor_003Ed__50))]
	private IEnumerator HandleFlashingInvalidColor()
	{
		return new _003CHandleFlashingInvalidColor_003Ed__50(0)
		{
			_003C_003E4__this = this
		};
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
		OnClicked.Invoke(m_Card);
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void OnDestroy()
	{
		if (m_Button != null)
		{
			m_Button.onClick.RemoveListener(HandleButtonClicked);
		}
		m_Binder.Unbind();
		StopAllCoroutines();
	}

	protected override void FindReferences()
	{
		base.FindReferences();
		if (m_Button == null)
		{
			m_Button = GetComponent<Button>();
		}
	}

	public UICardView()
	{
		OnEnter = new AEvent();
		OnSelected = new AEvent();
		OnClicked = new AEvent<Card>();
		m_CardColor = new Color(0f, 1f, 0f, 1f);
		m_InvalidColor = new Color(1f, 0f, 0f, 1f);
		m_AnimStartPos = Vector3.zero;
		m_AnimDuration = ANIMATION_MAX_DURATION;
		m_TargetBGColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
		m_TargetInvalidColor = new Color(0.7f, 0.4f, 0.9f, 1f);
		m_Binder = new AEventBinder();
	}
}
