using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UILevelButton : UIGolfButton
{
	[CompilerGenerated]
	private sealed class _003CHandleFlashingInvalidColor_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UILevelButton _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		private Color _003CstartColor_003E5__3;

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
		public _003CHandleFlashingInvalidColor_003Ed__30(int _003C_003E1__state)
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

	public readonly AEvent<LevelData> OnLevelRequested;

	[SerializeField]
	private Image m_FlagImage;

	[SerializeField]
	private Image m_BonusImage;

	[SerializeField]
	private Image m_BGImage;

	[SerializeField]
	private RawImage m_ThumbnailImage;

	[SerializeField]
	private Image m_FogImage;

	[SerializeField]
	private Image m_LastPlayedImage;

	[SerializeField]
	private Image m_InvalidInputImage;

	private Coroutine m_InvalidColorFlashCoroutine;

	private new readonly AEventBinder m_Binder;

	private static readonly Color UNLOCKED_COLOR;

	private static readonly Color LOCKED_COLOR;

	private const float COLOR_FLASH_DURATION = 0.3f;

	private static readonly Color INVALID_INPUT_COLOR;

	private OptionsManager m_Options;

	public LevelData Level { get; private set; }

	public bool IsUnlocked { get; private set; }

	public override void Initialize()
	{
	}

	private void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public void SetLevel(LevelData data)
	{
	}

	protected override void HandleButtonClicked()
	{
	}

	protected void HandleLevelUnlockToggleEnabled()
	{
		bool flag = UpdateLevelVisuals();
	}

	protected bool UpdateLevelVisuals()
	{
		return false;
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

	[IteratorStateMachine(typeof(_003CHandleFlashingInvalidColor_003Ed__30))]
	private IEnumerator HandleFlashingInvalidColor()
	{
		return null;
	}

	private void HandleSaveLoaded()
	{
		bool flag = UpdateLevelVisuals();
	}
}
