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
		public _003CDelayedCameraIntro_003Ed__28(int _003C_003E1__state)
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

	public Camera ThumbnailCamera 	{
		get
		{
			return m_ThumbnailCamera;
		}
	}

	public Vector3 InitialGameCameraPos { get; private set; }
	private void Awake()
	{
	}

	private void FixedUpdate()
	{
		FixedUpdateBackgroundColor();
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
		CinemachineVirtualCamera introVCamera = m_IntroVCamera;
		CinemachineVirtualCamera gameVCamera = m_GameVCamera;
		CinemachineVirtualCamera outroVCamera = m_OutroVCamera;
	}

	private void SetCameraPositions(float yPos)
	{
	}

	public void SetCameraOutro(bool reducedMotion)
	{
	}

	public void PlayWorldEndConfetti()
	{
		SetParticleEmission(m_WorldEndConfetti, set: true);
		SetParticleEmission(m_WorldEndStreakConfetti, set: true);
	}

	public void PauseWorldEndConfetti()
	{
		SetParticleEmission(m_WorldEndConfetti, set: false);
		SetParticleEmission(m_WorldEndStreakConfetti, set: false);
	}

	public void StopWorldEndConfetti()
	{
		m_WorldEndConfetti.Stop();
		m_WorldEndStreakConfetti.Stop();
	}

	private void SetConfettiEmission(bool set)
	{
		SetParticleEmission(m_WorldEndConfetti, set);
		SetParticleEmission(m_WorldEndStreakConfetti, set);
	}

	private void SetParticleEmission(ParticleSystem system, bool set)
	{
		//IL_0074: Expected Obj, but got I4
		if (!(system != null))
		{
			return;
		}
		if (set)
		{
			bool isPlaying = system.isPlaying;
			bool flag = !isPlaying;
			object obj = !flag;
			if (obj == null)
			{
				system.Play();
			}
		}
		ParticleSystem.EmissionModule emission = system.emission;
		ParticleSystem.EmissionModule emissionModule = default;
		emissionModule.enabled = set;
	}

	public void ForceBackgroundColor(Color col)
	{
		Color targetBackgroundColor = default;
		m_TargetBackgroundColor = targetBackgroundColor;
		SetBackgroundColor(col);
	}

	private void FixedUpdateBackgroundColor()
	{
	}

	private void SetBackgroundColor(Color col)
	{
	}
}
