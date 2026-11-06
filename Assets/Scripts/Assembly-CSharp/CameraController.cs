using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using LSTools;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class CameraController : AModule
{
	[CompilerGenerated]
	private sealed class _003CDelayedCameraIntro_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CameraController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedCameraIntro_003Ed__28(int _003C_003E1__state)
		{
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

	[SerializeField]
	private Camera m_Camera;

	[SerializeField]
	private Camera m_ThumbnailCamera;

	[SerializeField]
	private PostProcessLayer m_PostLayer;

	[SerializeField]
	[Space]
	private CinemachineVirtualCamera m_IntroVCamera;

	[SerializeField]
	private CinemachineVirtualCamera m_GameVCamera;

	[SerializeField]
	private CinemachineVirtualCamera m_OutroVCamera;

	[SerializeField]
	[Space]
	private ParticleSystem m_WorldEndConfetti;

	[SerializeField]
	private ParticleSystem m_WorldEndStreakConfetti;

	[SerializeField]
	private FadeAnimation m_FadeAnimation;

	private Color m_TargetBackgroundColor;

	private Color m_CurrentBackgroundColor;

	private Coroutine m_IntroCoroutine;

	private const float DEFAULT_HORIZONTAL_ZOOM = 6f;

	private const float DEFAULT_VERTICAL_ZOOM = 5f;

	public const float DEFAULT_THUMBNAIL_ZOOM = 5f;

	private const float DEFAULT_INTRO_Y_POS = 13f;

	private const float COLOR_LERP_SPEED = 0.03f;

	public Camera ThumbnailCamera => null;

	public Vector3 InitialGameCameraPos { get; private set; }

	private void Awake()
	{
	}

	private void FixedUpdate()
	{
	}

	protected override void HandleInitialization()
	{
	}

	protected override void HandleUninitialization()
	{
	}

	public void SetCameraIntro(LevelData data, bool isFromMain, bool isRestarting, bool reducedMotion)
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedCameraIntro_003Ed__28))]
	private IEnumerator DelayedCameraIntro()
	{
		return null;
	}

	private void SetCameraXPosition(CinemachineVirtualCamera cam, float x)
	{
	}

	private void SetOrthographicSize(float size)
	{
	}

	private void SetCameraPositions(float yPos)
	{
	}

	public void SetCameraOutro(bool reducedMotion)
	{
	}

	public void PlayWorldEndConfetti()
	{
	}

	public void PauseWorldEndConfetti()
	{
	}

	public void StopWorldEndConfetti()
	{
	}

	private void SetConfettiEmission(bool set)
	{
	}

	private void SetParticleEmission(ParticleSystem system, bool set)
	{
	}

	public void ForceBackgroundColor(Color col)
	{
	}

	private void FixedUpdateBackgroundColor()
	{
	}

	private void SetBackgroundColor(Color col)
	{
	}
}
