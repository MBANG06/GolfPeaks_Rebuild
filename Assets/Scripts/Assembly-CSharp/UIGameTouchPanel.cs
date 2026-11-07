using LSTools;
using Rewired.ComponentControls;
using UnityEngine;
using System;using UnityEngine.Events;
public class UIGameTouchPanel : AUIPanel
{
	public readonly AEvent OnAimStarted;

	public readonly AEvent OnAimFinished;

	public readonly AEvent<EDirection, bool> OnDirectionChanged;

	public readonly AEvent OnLaunchRequested;

	[SerializeField]
	private TouchPad m_Pad;

	[SerializeField]
	private UITouchMarkerWidget m_Marker;

	private Vector2 m_CurrentPadValue;

	private LevelManager m_LevelMgr;

	private const float LAUNCH_THRESHOLD = 30f;

	public bool IsAiming { get; private set; }

	public bool IsValid { get; private set; }

	public override void Initialize()
	{
	}

	public override void Uninitialize()
	{
	}

	public void SetMarkerValid(bool set)
	{
		IsValid = set;
		m_Marker.SetValid(set);
	}

	private void HandlePadPressDown()
	{
	}

	private void HandlePadValueChanged(Vector2 value)
	{
	}

	private void HandlePadPressUp()
	{
	}

	private void UpdateMarker()
	{
	}

	private bool CanLaunch()
	{
		return false;
	}

	private Ball GetBall()
	{
		bool flag = m_LevelMgr != null;
		bool flag2 = !flag;
		Ball result = null;
		if (!flag2)
		{
			LevelManager levelMgr = m_LevelMgr;
			if ((object)m_LevelMgr == null)
			{
				return (Ball)(object)new NullReferenceException();
			}
			Level level = levelMgr.CurrentLevel;
			result = ((levelMgr.CurrentLevel == null) ? null : level.Ball);
		}
		return result;
	}
}
