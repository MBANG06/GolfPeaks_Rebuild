using LSTools;
using Rewired.ComponentControls;
using UnityEngine;
using UnityEngine.Events;

public class UIGameTouchPanel : AUIPanel
{
	public readonly AEvent OnAimStarted = new AEvent();

	public readonly AEvent OnAimFinished = new AEvent();

	public readonly AEvent<EDirection, bool> OnDirectionChanged = new AEvent<EDirection, bool>();

	public readonly AEvent OnLaunchRequested = new AEvent();

	[SerializeField]
	private TouchPad m_Pad;

	[SerializeField]
	private UITouchMarkerWidget m_Marker;

	private Vector2 m_CurrentPadValue = Vector2.zero;

	private LevelManager m_LevelMgr;

	private const float LAUNCH_THRESHOLD = 30f;

	public bool IsAiming { get; private set; }

	public bool IsValid { get; private set; }

	public override void Initialize()
	{
		base.Initialize();
		m_Pad.PressDownEvent += HandlePadPressDown;
		m_Pad.PressUpEvent += HandlePadPressUp;
		m_Pad.ValueChangedEvent += HandlePadValueChanged;
		m_Marker.Initialize();
		m_LevelMgr = GolfManager.Instance.Game.LevelMgr;
	}

	public override void Uninitialize()
	{
		m_Pad.ValueChangedEvent -= HandlePadValueChanged;
		m_Pad.PressUpEvent -= HandlePadPressUp;
		m_Pad.PressDownEvent -= HandlePadPressDown;
		base.Uninitialize();
	}

	public void SetMarkerValid(bool set)
	{
		IsValid = set;
		m_Marker.SetValid(set);
	}

	private void HandlePadPressDown()
	{
		m_Marker.SetVisible(true);
		m_Marker.SetRootPosition(m_Pad.touchStartPosition);
		UpdateMarker();
		IsAiming = true;
		HandlePadValueChanged(Vector2.zero);
		OnAimStarted.Invoke();
	}

	private void HandlePadValueChanged(Vector2 value)
	{
		if (!IsAiming)
		{
			return;
		}
		m_CurrentPadValue = value;
		UpdateMarker();
		if (IsValid)
		{
			bool canLaunch = CanLaunch();
			EDirection dir = DirectionHelper.GetDirectionFromVector(GolfManager.Instance.Options.PullControls ? (-value) : value);
			OnDirectionChanged.Invoke(dir, canLaunch);
		}
	}

	private void HandlePadPressUp()
	{
		IsAiming = false;
		OnAimFinished.Invoke();
		if (CanLaunch())
		{
			OnLaunchRequested.Invoke();
		}
		m_CurrentPadValue = Vector2.zero;
		Ball ball = GetBall();
		if (ball != null)
		{
			ball.AimVisual.SetVisible(false);
		}
		m_Marker.SetVisible(false);
	}

	private void UpdateMarker()
	{
		float sign = (GolfManager.Instance.Options.PullControls ? (-1f) : 1f);
		Vector2 direction = (m_Pad.touchPosition - m_Pad.touchStartPosition) * sign;
		m_Marker.UpdateVisuals(direction, CanLaunch());
	}

	private bool CanLaunch()
	{
		return m_CurrentPadValue.magnitude >= LAUNCH_THRESHOLD;
	}

	private Ball GetBall()
	{
		if (m_LevelMgr != null && m_LevelMgr.CurrentLevel != null)
		{
			return m_LevelMgr.CurrentLevel.Ball;
		}
		return null;
	}
}
