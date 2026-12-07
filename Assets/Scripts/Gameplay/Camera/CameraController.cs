using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using LSTools;
using UnityEngine;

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
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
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
			switch (_003C_003E1__state)
			{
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
				_003C_003E4__this.m_GameVCamera.gameObject.SetActive(true);
				break;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private Camera m_Camera;

	[SerializeField]
	private Camera m_ThumbnailCamera;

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

	private enum BlendCurveStyle
	{
		Cut,
		EaseInOut,
		EaseIn
	}

	private const float DEFAULT_BLEND_DURATION = 1.4f;

	private CinemachineVirtualCamera m_TargetVCamera;

	private Vector3 m_BlendStartPosition;

	private Quaternion m_BlendStartRotation;

	private float m_BlendStartOrthoSize;

	private Vector3 m_CurrentDriverPosition;

	private Quaternion m_CurrentDriverRotation;

	private float m_CurrentDriverOrthoSize;

	private bool m_HasDriverPose;

	private float m_BlendElapsed;

	private float m_BlendDuration;

	private BlendCurveStyle m_BlendCurveStyle;

	private CameraShaker m_CameraShaker;

	private Vector3 m_InitialCameraLocalPos;

	private bool m_HasInitialCameraLocalPos;

	private Vector3 m_LastDrivenLocalPos;

	private bool m_HasLastDrivenLocalPos;

	public Camera ThumbnailCamera
	{
		get
		{
			return m_ThumbnailCamera;
		}
	}

	public Vector3 InitialGameCameraPos { get; private set; }

	private void Awake()
	{
		bool isHorizontal = GolfManager.Instance != null && GolfManager.Instance.IsHorizontal;
		SetOrthographicSize(isHorizontal ? DEFAULT_HORIZONTAL_ZOOM : DEFAULT_VERTICAL_ZOOM);
		if (m_GameVCamera != null)
		{
			InitialGameCameraPos = m_GameVCamera.transform.localPosition;
		}
		if (m_Camera != null)
		{
			m_CurrentBackgroundColor = m_Camera.backgroundColor;
			m_TargetBackgroundColor = m_Camera.backgroundColor;
		}
		if (m_ThumbnailCamera != null)
		{
			m_ThumbnailCamera.gameObject.SetActive(false);
		}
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
		if (data == null)
		{
			return;
		}
		bool isHorizontal = GolfManager.Instance != null && GolfManager.Instance.IsHorizontal;
		LevelCameraData cameraData;
		if (isHorizontal)
		{
			cameraData = data.HorizontalCameraData;
		}
		else if (PlatformManager.WidescreenPhoneCheck)
		{
			cameraData = data.VerticalIPXCameraData;
		}
		else
		{
			cameraData = data.VerticalCameraData;
		}
		SetCameraXPosition(m_IntroVCamera, cameraData.Offset.x);
		SetCameraXPosition(m_OutroVCamera, cameraData.Offset.x);
		if (m_GameVCamera != null)
		{
			m_GameVCamera.gameObject.SetActive(false);
		}
		if (m_OutroVCamera != null)
		{
			m_OutroVCamera.gameObject.SetActive(false);
		}
		if (m_IntroVCamera != null)
		{
			m_IntroVCamera.gameObject.SetActive(true);
		}
		WorldPaletteData palette = data.GetPalette();
		if (palette != null)
		{
			m_TargetBackgroundColor = palette.BackgroundColor;
			if (isFromMain)
			{
				SetBackgroundColor(m_TargetBackgroundColor);
			}
		}
		if (m_GameVCamera != null)
		{
			m_GameVCamera.transform.localPosition = InitialGameCameraPos + new Vector3(cameraData.Offset.x, cameraData.Offset.y, 0f);
		}
		SetOrthographicSize((isHorizontal ? DEFAULT_HORIZONTAL_ZOOM : DEFAULT_VERTICAL_ZOOM) + cameraData.Zoom);
		SetCameraPositions(DEFAULT_INTRO_Y_POS + cameraData.IntroOffset);
		if (!isRestarting)
		{
			GolfManager.PlaySFX(ESFXType.CameraIntro);
		}
		if (m_IntroCoroutine != null)
		{
			StopCoroutine(m_IntroCoroutine);
			m_IntroCoroutine = null;
		}
		if (reducedMotion)
		{
			if (m_GameVCamera != null)
			{
				m_GameVCamera.gameObject.SetActive(true);
			}
			if (m_OutroVCamera != null)
			{
				m_OutroVCamera.gameObject.SetActive(false);
			}
			if (m_IntroVCamera != null)
			{
				m_IntroVCamera.gameObject.SetActive(false);
			}
			if (m_FadeAnimation != null)
			{
				m_FadeAnimation.StartFadeInAnimation();
			}
		}
		else
		{
			m_IntroCoroutine = StartCoroutine(DelayedCameraIntro());
		}
	}

	[IteratorStateMachine(typeof(_003CDelayedCameraIntro_003Ed__28))]
	private IEnumerator DelayedCameraIntro()
	{
		yield return null;
		yield return null;
		m_GameVCamera.gameObject.SetActive(true);
	}

	private void SetCameraXPosition(CinemachineVirtualCamera cam, float x)
	{
		if (cam == null)
		{
			return;
		}
		Vector3 localPosition = cam.transform.localPosition;
		localPosition.x = x;
		cam.transform.localPosition = localPosition;
	}

	private void SetOrthographicSize(float size)
	{
		if (m_IntroVCamera != null)
		{
			m_IntroVCamera.m_Lens.OrthographicSize = size;
		}
		if (m_GameVCamera != null)
		{
			m_GameVCamera.m_Lens.OrthographicSize = size;
		}
		if (m_OutroVCamera != null)
		{
			m_OutroVCamera.m_Lens.OrthographicSize = size;
		}
	}

	private void SetCameraPositions(float yPos)
	{
		if (m_IntroVCamera == null)
		{
			return;
		}
		Vector3 localPosition = m_IntroVCamera.transform.localPosition;
		localPosition.y = yPos;
		m_IntroVCamera.transform.localPosition = localPosition;
		if (m_OutroVCamera != null)
		{
			m_OutroVCamera.transform.localPosition = localPosition;
		}
	}

	public void SetCameraOutro(bool reducedMotion)
	{
		if (reducedMotion)
		{
			if (m_GameVCamera != null)
			{
				m_GameVCamera.gameObject.SetActive(true);
			}
			if (m_OutroVCamera != null)
			{
				m_OutroVCamera.gameObject.SetActive(false);
			}
			if (m_IntroVCamera != null)
			{
				m_IntroVCamera.gameObject.SetActive(false);
			}
			if (m_FadeAnimation != null)
			{
				m_FadeAnimation.StartFadeOutAnimation(0f);
			}
		}
		else if (m_OutroVCamera != null)
		{
			m_OutroVCamera.gameObject.SetActive(true);
		}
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
		if (m_WorldEndConfetti != null)
		{
			m_WorldEndConfetti.Stop();
		}
		if (m_WorldEndStreakConfetti != null)
		{
			m_WorldEndStreakConfetti.Stop();
		}
	}

	private void SetConfettiEmission(bool set)
	{
		SetParticleEmission(m_WorldEndConfetti, set);
		SetParticleEmission(m_WorldEndStreakConfetti, set);
	}

	private void SetParticleEmission(ParticleSystem system, bool set)
	{
		if (!(system != null))
		{
			return;
		}
		if (set && !system.isPlaying)
		{
			system.Play();
		}
		ParticleSystem.EmissionModule emission = system.emission;
		emission.enabled = set;
	}

	public void ForceBackgroundColor(Color col)
	{
		m_TargetBackgroundColor = col;
		SetBackgroundColor(col);
	}

	private void FixedUpdateBackgroundColor()
	{
		if (m_CurrentBackgroundColor == m_TargetBackgroundColor)
		{
			return;
		}
		m_CurrentBackgroundColor += (m_TargetBackgroundColor - m_CurrentBackgroundColor) * COLOR_LERP_SPEED;
		SetBackgroundColor(m_CurrentBackgroundColor);
	}

	private void SetBackgroundColor(Color col)
	{
		m_CurrentBackgroundColor = col;
		if (m_Camera != null)
		{
			m_Camera.backgroundColor = col;
		}
	}

	private void OnEnable()
	{
		EnsureCameraShakerBaseline();
	}

	private void LateUpdate()
	{
		if (m_Camera == null)
		{
			return;
		}
		EnsureCameraShakerBaseline();
		CinemachineVirtualCamera nextVCamera = SelectActiveVCamera();
		if (nextVCamera == null)
		{
			return;
		}
		if (nextVCamera != m_TargetVCamera)
		{
			BeginCameraTransition(nextVCamera);
		}
		else if (m_BlendDuration > 0f && m_BlendElapsed < m_BlendDuration)
		{
			m_BlendElapsed = Mathf.Min(m_BlendElapsed + Time.deltaTime, m_BlendDuration);
		}
		ApplyCameraPose(nextVCamera);
	}

	private void EnsureCameraShakerBaseline()
	{
		if (m_Camera == null)
		{
			return;
		}
		if (!m_HasInitialCameraLocalPos)
		{
			m_CameraShaker = m_Camera.GetComponent<CameraShaker>();
			m_InitialCameraLocalPos = m_Camera.transform.localPosition;
			m_HasInitialCameraLocalPos = true;
		}
		if (m_CameraShaker == null && CameraShaker.Instance != null && CameraShaker.Instance.gameObject == m_Camera.gameObject)
		{
			m_CameraShaker = CameraShaker.Instance;
			if (m_HasLastDrivenLocalPos)
			{
				m_InitialCameraLocalPos = m_LastDrivenLocalPos;
			}
		}
	}

	private CinemachineVirtualCamera SelectActiveVCamera()
	{
		CinemachineVirtualCamera best = null;
		int bestPriority = int.MinValue;
		ConsiderVCamera(m_OutroVCamera, ref best, ref bestPriority);
		ConsiderVCamera(m_GameVCamera, ref best, ref bestPriority);
		ConsiderVCamera(m_IntroVCamera, ref best, ref bestPriority);
		return best;
	}

	private static void ConsiderVCamera(CinemachineVirtualCamera candidate, ref CinemachineVirtualCamera best, ref int bestPriority)
	{
		if (candidate == null || !candidate.gameObject.activeInHierarchy || !candidate.enabled)
		{
			return;
		}
		int priority = GetVCameraPriority(candidate);
		if (best == null || priority > bestPriority)
		{
			best = candidate;
			bestPriority = priority;
		}
	}

	private static int GetVCameraPriority(CinemachineVirtualCamera vcam)
	{
		int priority = vcam.Priority;
		return priority != 0 ? priority : vcam.m_Priority;
	}

	private void BeginCameraTransition(CinemachineVirtualCamera nextVCamera)
	{
		CinemachineVirtualCamera previousVCamera = m_TargetVCamera;
		m_TargetVCamera = nextVCamera;
		if (previousVCamera == null || nextVCamera == m_IntroVCamera)
		{
			m_BlendCurveStyle = BlendCurveStyle.Cut;
			m_BlendDuration = 0f;
			m_BlendElapsed = 0f;
			return;
		}
		if (m_HasDriverPose)
		{
			m_BlendStartPosition = m_CurrentDriverPosition;
			m_BlendStartRotation = m_CurrentDriverRotation;
			m_BlendStartOrthoSize = m_CurrentDriverOrthoSize;
		}
		else
		{
			m_BlendStartPosition = m_Camera.transform.position;
			m_BlendStartRotation = m_Camera.transform.rotation;
			m_BlendStartOrthoSize = m_Camera.orthographicSize;
		}
		m_BlendElapsed = 0f;
		m_BlendDuration = DEFAULT_BLEND_DURATION;
		if (previousVCamera == m_IntroVCamera && nextVCamera == m_GameVCamera)
		{
			m_BlendCurveStyle = BlendCurveStyle.EaseInOut;
		}
		else if (previousVCamera == m_GameVCamera && nextVCamera == m_OutroVCamera)
		{
			m_BlendCurveStyle = BlendCurveStyle.EaseIn;
		}
		else
		{
			m_BlendCurveStyle = BlendCurveStyle.EaseInOut;
		}
	}

	private static float EvaluateBlendWeight(float t, BlendCurveStyle style)
	{
		t = Mathf.Clamp01(t);
		switch (style)
		{
		case BlendCurveStyle.Cut:
			return 1f;
		case BlendCurveStyle.EaseIn:
			return t * t;
		default:
			return t * t * (3f - 2f * t);
		}
	}

	private void ApplyCameraPose(CinemachineVirtualCamera targetVCamera)
	{
		Vector3 targetPosition = targetVCamera.transform.position;
		Quaternion targetRotation = targetVCamera.transform.rotation;
		float targetOrthoSize = targetVCamera.m_Lens.OrthographicSize;

		if (m_BlendCurveStyle == BlendCurveStyle.Cut || m_BlendDuration <= 0f || m_BlendElapsed >= m_BlendDuration)
		{
			m_CurrentDriverPosition = targetPosition;
			m_CurrentDriverRotation = targetRotation;
			m_CurrentDriverOrthoSize = targetOrthoSize;
		}
		else
		{
			float weight = EvaluateBlendWeight(m_BlendElapsed / m_BlendDuration, m_BlendCurveStyle);
			m_CurrentDriverPosition = Vector3.Lerp(m_BlendStartPosition, targetPosition, weight);
			m_CurrentDriverRotation = Quaternion.Slerp(m_BlendStartRotation, targetRotation, weight);
			m_CurrentDriverOrthoSize = Mathf.Lerp(m_BlendStartOrthoSize, targetOrthoSize, weight);
		}
		m_HasDriverPose = true;

		Vector3 shakeOffset = Vector3.zero;
		bool hasShakeOffset = false;
		if (m_CameraShaker != null && (!m_HasLastDrivenLocalPos || (m_Camera.transform.localPosition - m_LastDrivenLocalPos).sqrMagnitude > 1e-8f))
		{
			shakeOffset = m_Camera.transform.localPosition - m_InitialCameraLocalPos;
			hasShakeOffset = true;
		}

		m_Camera.transform.position = m_CurrentDriverPosition;
		m_Camera.transform.rotation = m_CurrentDriverRotation;
		m_LastDrivenLocalPos = m_Camera.transform.localPosition;
		m_HasLastDrivenLocalPos = true;

		if (hasShakeOffset)
		{
			m_Camera.transform.localPosition = m_LastDrivenLocalPos + shakeOffset;
		}

		if (m_CurrentDriverOrthoSize > 0f)
		{
			m_Camera.orthographicSize = m_CurrentDriverOrthoSize;
		}
	}
}
