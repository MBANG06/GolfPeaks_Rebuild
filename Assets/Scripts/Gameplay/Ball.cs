using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LSTools;
using UnityEngine;

public class Ball : CachedMonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCor_MoveRotationAnim_003Ed__106 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Ball _003C_003E4__this;

		private float _003Ctimer_003E5__2;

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
		public _003CCor_MoveRotationAnim_003Ed__106(int _003C_003E1__state)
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
				if (BALL_ROTATION_DELAY < _003Ctimer_003E5__2)
				{
					_003Ctimer_003E5__2 = 0f;
					if (_003C_003E4__this.m_BallSprites != null)
					{
						Vector3 localEulerAngles = _003C_003E4__this.m_BallSprites.localEulerAngles;
						_003C_003E4__this.m_BallSprites.localRotation = Quaternion.Euler(0f, 0f, localEulerAngles.z + BALL_ROTATION_OFFSET);
					}
				}
				break;
			default:
				return false;
			}
			_003C_003E2__current = null;
			_003Ctimer_003E5__2 += Time.deltaTime;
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
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCor_WallBounceAnim_003Ed__103 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Ball _003C_003E4__this;

		public bool useX;

		private float _003Ctimer_003E5__2;

		private Vector3 _003Cscale_003E5__3;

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
		public _003CCor_WallBounceAnim_003Ed__103(int _003C_003E1__state)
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
				_003Cscale_003E5__3 = Vector3.one;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			default:
				return false;
			}
			if (_003C_003E4__this.m_WallBounceAnimDuration <= _003Ctimer_003E5__2)
			{
				if (_003C_003E4__this.m_BallVisuals != null)
				{
					_003C_003E4__this.m_BallVisuals.localScale = Vector3.one;
				}
				_003C_003E4__this.m_WallBounceAnimCoroutine = null;
				return false;
			}
			float num = _003C_003E4__this.m_WallBounceAnimCurve.Evaluate(_003Ctimer_003E5__2 / _003C_003E4__this.m_WallBounceAnimDuration);
			if (useX)
			{
				_003Cscale_003E5__3.x = num;
			}
			else
			{
				_003Cscale_003E5__3.z = num;
			}
			if (_003C_003E4__this.m_BallVisuals != null)
			{
				_003C_003E4__this.m_BallVisuals.localScale = _003Cscale_003E5__3;
			}
			_003C_003E2__current = null;
			_003Ctimer_003E5__2 += Time.deltaTime;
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
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CExecuteActionQueue_003Ed__91 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Ball _003C_003E4__this;

		private bool _003Cresult_003E5__2;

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
		public _003CExecuteActionQueue_003Ed__91(int _003C_003E1__state)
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
				_003C_003E4__this.CreateNewTrail();
				if (_003C_003E4__this.m_HitParticles != null)
				{
					_003C_003E4__this.m_HitParticles.Play();
				}
				_003C_003E4__this.PlayMoveRotationAnim();
				_003Cresult_003E5__2 = false;
				break;
			case 1:
				_003C_003E1__state = -1;
				if (_003Cresult_003E5__2)
				{
					_003C_003E4__this.FinishExecution();
					_003C_003E4__this.OnActionQueueFinished.Invoke();
					return false;
				}
				break;
			default:
				return false;
			}
			_003Cresult_003E5__2 = _003C_003E4__this.m_ActionQueue.Update();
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
			throw new NotSupportedException();
		}
	}

	public readonly AEvent OnActionQueueFinished;

	[SerializeField]
	private Transform m_BallVisuals;

	[SerializeField]
	private Transform m_BallTransform;

	[SerializeField]
	private Transform m_BallSprites;

	[SerializeField]
	private Transform m_ShadowTransform;

	[SerializeField]
	private List<SpriteRenderer> m_Renderers;

	[SerializeField]
	private ParticleSystem m_HitParticles;

	[SerializeField]
	private TrailRenderer m_TrailTemplate;

	[SerializeField]
	private AnimationCurve m_WallBounceAnimCurve;

	[Range(0.05f, 1f)]
	[SerializeField]
	private float m_WallBounceAnimDuration;

	[SerializeField]
	private ParticleSystem m_WallBounceParticles;

	[SerializeField]
	private BallAimVisual m_AimVisual;

	[NonSerialized]
	private TrailRenderer m_CurrentTrail;

	[NonSerialized]
	private List<TrailRenderer> m_ActiveTrails;

	private ABlock m_CurrentLogicBlock;

	private ActionQueue m_ActionQueue;

	private Vector3 m_InitialShadowScale;

	private Coroutine m_ActionQueueCoroutine;

	private Coroutine m_MoveRotationAnimCoroutine;

	private Coroutine m_WallBounceAnimCoroutine;

	private static readonly Vector2 SHADOW_SCALE_RANGE = new Vector2(1f, 0.5f);

	private const float BALL_ROTATION_DELAY = 0.15f;

	private const float BALL_ROTATION_OFFSET = 30f;

	public Ball()
	{
		OnActionQueueFinished = new AEvent();
		m_WallBounceAnimCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		m_ActiveTrails = new List<TrailRenderer>();
		m_InitialShadowScale = Vector3.one;
	}

	public BallAimVisual AimVisual
	{
		get
		{
			return m_AimVisual;
		}
	}

	public EDirection Direction { get; set; }

	public int Air { get; set; }

	public int Roll { get; set; }

	public bool InAir { get; private set; }

	public bool IsLanding => InAir && Air < 1;

	public bool IsOutOfBounds { get; private set; }

	public bool JustBouncedOffWall { get; private set; }

	public ABlock CurrentLogicBlock
	{
		get
		{
			return m_CurrentLogicBlock;
		}
		set
		{
			PrevLogicBlock = m_CurrentLogicBlock;
			m_CurrentLogicBlock = value;
		}
	}

	public ABlock PrevLogicBlock { get; set; }

	public ABlock StartMoveBlock { get; private set; }

	public ABlock LastSafeBlock { get; set; }

	public ABlock CurrentVisualBlock { get; set; }

	public EBlockTerrainType CurrentTerrainType { get; private set; }

	public int HighestVisualElevation { get; set; }

	public float LastBaseMovementElevation { get; set; }

	public void Initialize(ABlock block)
	{
		SetCurrentTerrainType(EBlockTerrainType.None, -1, isLanding: true);
		if (m_ShadowTransform != null)
		{
			m_InitialShadowScale = m_ShadowTransform.localScale;
		}
		ForcePosition(block);
		Air = 0;
		Roll = 0;
		if (m_TrailTemplate != null)
		{
			m_TrailTemplate.gameObject.SetActive(value: false);
		}
		UnparentCurrentTrail();
	}

	public void Uninitialize()
	{
		StopAllCoroutines();
		m_ActionQueueCoroutine = null;
		m_MoveRotationAnimCoroutine = null;
		m_WallBounceAnimCoroutine = null;
		ClearActiveTrails();
		GolfManager.StopSFX(ESFXType.IceSlide);
		GolfManager.StopSFX(ESFXType.Conveyor);
	}

	public void ForcePosition(ABlock block, bool forcePrev = true)
	{
		CurrentVisualBlock = block;
		CurrentLogicBlock = block;
		if (block != null)
		{
			SetVisualPosition(block.GetBallRootMidPosition(), 0f);
		}
		if (forcePrev)
		{
			PrevLogicBlock = m_CurrentLogicBlock;
		}
	}

	public void SetVisualPosition(Vector3 rootPos, float elvRatio)
	{
		Transform.position = rootPos;
		Vector3 position = Transform.position;
		if (m_BallTransform != null)
		{
			Vector3 position2 = m_BallTransform.position;
			position2.y = Mathf.Lerp(position.y, (float)(HighestVisualElevation + 3) * 0.5f, elvRatio);
			m_BallTransform.position = position2;
		}
		SetShadowScale(elvRatio);
	}

	public void SetShadowScale(float ratio)
	{
		if (m_ShadowTransform == null)
		{
			return;
		}
		if (ratio < 0f)
		{
			ratio = 0f;
		}
		float num = Mathf.Lerp(SHADOW_SCALE_RANGE.x, SHADOW_SCALE_RANGE.y, ratio);
		m_ShadowTransform.localScale = new Vector3(num * m_InitialShadowScale.x, num * m_InitialShadowScale.y, num * m_InitialShadowScale.z);
	}

	public void SetShadowVisibility(bool set)
	{
		if (m_ShadowTransform != null)
		{
			GameObject gameObject = m_ShadowTransform.gameObject;
			gameObject.SetActive(set);
		}
	}

	public void Launch(Card card, EDirection dir)
	{
		if (card == null || m_CurrentLogicBlock == null)
		{
			return;
		}
		Direction = dir;
		InAir = false;
		Air = card.Air;
		Roll = card.Roll;
		JustBouncedOffWall = false;
		m_ActionQueue = new ActionQueue();
		HighestVisualElevation = m_CurrentLogicBlock.GetVisualElevation();
		Level currentLevel = (GolfManager.Instance != null && GolfManager.Instance.Game != null && GolfManager.Instance.Game.LevelMgr != null) ? GolfManager.Instance.Game.LevelMgr.CurrentLevel : null;
		StartMoveBlock = m_CurrentLogicBlock;
		LastSafeBlock = m_CurrentLogicBlock;
		if (Air > 0)
		{
			GolfManager.PlaySFX(ESFXType.BallAirHit);
		}
		else if (Roll > 0)
		{
			GolfManager.PlaySFX(ESFXType.BallRollHit);
		}
		m_ActionQueue.AddAction(new PauseAction(0.1f));
		for (int i = 0; ; i++)
		{
			if (Air > 0)
			{
				if (i > 998)
				{
					break;
				}
			}
			else
			{
				if (i > 998 || Roll < 1)
				{
					break;
				}
				ABlock currentLogicBlock = m_CurrentLogicBlock;
				if (currentLogicBlock == null)
				{
					break;
				}
				if (!currentLogicBlock.IsSloped && currentLogicBlock.CanBeSafe)
				{
					LastSafeBlock = m_CurrentLogicBlock;
				}
			}
			ABlock currentLogicBlock2 = m_CurrentLogicBlock;
			if (currentLogicBlock2 == null)
			{
				break;
			}
			currentLogicBlock2.Exit(this);
			InAir = Air > 0;
			if (Air > 0 || Roll > 0)
			{
				if (currentLevel == null)
				{
					break;
				}
				ABlock blockInDirection = currentLevel.GetBlockInDirection(m_CurrentLogicBlock, Direction);
				if (InAir)
				{
					if (blockInDirection == null)
					{
						break;
					}
				}
				else
				{
					if (blockInDirection == null)
					{
						break;
					}
					if (!blockInDirection.CheckElevationDifference(m_CurrentLogicBlock, Direction))
					{
						blockInDirection = m_CurrentLogicBlock;
						Direction = DirectionHelper.GetReverseDirection(Direction);
						m_ActionQueue.AddAction(new BallWallbounceAnimAction(this, Direction));
						JustBouncedOffWall = true;
					}
				}
				blockInDirection.Enter(this);
				JustBouncedOffWall = false;
			}
		}
		InAir = false;
		m_ActionQueueCoroutine = StartCoroutine(ExecuteActionQueue());
	}

	public void AddAction(AAction action)
	{
		m_ActionQueue.AddAction(action);
	}

	public bool CancelExecution()
	{
		if (m_ActionQueueCoroutine != null)
		{
			StopCoroutine(m_ActionQueueCoroutine);
			ResetWallBounceAnim();
			FinishExecution();
			return true;
		}
		return false;
	}

	[IteratorStateMachine(typeof(_003CExecuteActionQueue_003Ed__91))]
	private IEnumerator ExecuteActionQueue()
	{
		return new _003CExecuteActionQueue_003Ed__91(0)
		{
			_003C_003E4__this = this
		};
	}

	private void FinishExecution()
	{
		m_ActionQueueCoroutine = null;
		UnparentCurrentTrail();
		if (m_MoveRotationAnimCoroutine != null)
		{
			StopCoroutine(m_MoveRotationAnimCoroutine);
			m_MoveRotationAnimCoroutine = null;
		}
		SetShadowVisibility(set: true);
		SetCurrentTerrainType(EBlockTerrainType.None, -1, isLanding: true);
	}

	public void ConsumeMove()
	{
		if (Air >= 1)
		{
			Air--;
			if (Air == 0 && m_CurrentLogicBlock.CanBeSafe)
			{
				m_ActionQueue.AddAction(new PlaySFXAction(ESFXType.BallFallShort));
			}
		}
		else
		{
			Roll--;
		}
	}

	public void AbsorbMove()
	{
		Air = 0;
		Roll = 0;
	}

	public void SetOutOfBounds(bool set)
	{
		IsOutOfBounds = set;
		foreach (SpriteRenderer renderer in m_Renderers)
		{
			if (renderer != null)
			{
				renderer.gameObject.SetActive(!set);
			}
		}
	}

	public void CreateNewTrail()
	{
		if (m_CurrentTrail != null)
		{
			return;
		}
		if (m_TrailTemplate != null)
		{
			m_CurrentTrail = UnityEngine.Object.Instantiate(m_TrailTemplate, m_TrailTemplate.transform.parent);
			m_CurrentTrail.gameObject.SetActive(value: true);
			m_ActiveTrails.Add(m_CurrentTrail);
		}
	}

	public void UnparentCurrentTrail()
	{
		if (m_CurrentTrail != null)
		{
			Transform transform = m_CurrentTrail.transform;
			transform.parent = null;
			m_CurrentTrail = null;
		}
	}

	public void ClearActiveTrails()
	{
		foreach (TrailRenderer activeTrail in m_ActiveTrails)
		{
			if (activeTrail != null)
			{
				UnityEngine.Object.Destroy(activeTrail.gameObject);
			}
		}
		m_ActiveTrails.Clear();
	}

	public void SetCurrentTerrainType(EBlockTerrainType type)
	{
		SetCurrentTerrainType(type, -1, isLanding: true);
	}

	public void SetCurrentTerrainType(EBlockTerrainType type, int air, bool isLanding)
	{
		if (CurrentTerrainType == type && !isLanding)
		{
			return;
		}
		switch (CurrentTerrainType)
		{
		case EBlockTerrainType.Ice:
			GolfManager.StopSFX(ESFXType.IceSlide);
			break;
		case EBlockTerrainType.Conveyor:
			GolfManager.StopSFX(ESFXType.Conveyor);
			break;
		}
		CurrentTerrainType = type;
		if (air < 1 || isLanding)
		{
			switch (type)
			{
			case EBlockTerrainType.Ice:
				GolfManager.PlaySFX(ESFXType.IceSlide);
				break;
			case EBlockTerrainType.Conveyor:
				GolfManager.PlaySFX(ESFXType.Conveyor);
				break;
			}
		}
	}

	public void StopTerrainTypeSounds()
	{
		GolfManager.StopSFX(ESFXType.IceSlide);
		GolfManager.StopSFX(ESFXType.Conveyor);
	}

	public void PlayWallBounceAnim(EDirection dir)
	{
		ResetWallBounceAnim();
		if (m_WallBounceParticles != null)
		{
			m_WallBounceParticles.Play();
		}
		if (dir != EDirection.None)
		{
			bool useX = dir == EDirection.NW || dir == EDirection.SE;
			m_WallBounceAnimCoroutine = StartCoroutine(Cor_WallBounceAnim(useX));
		}
	}

	[IteratorStateMachine(typeof(_003CCor_WallBounceAnim_003Ed__103))]
	private IEnumerator Cor_WallBounceAnim(bool useX)
	{
		return new _003CCor_WallBounceAnim_003Ed__103(0)
		{
			_003C_003E4__this = this,
			useX = useX
		};
	}

	private void ResetWallBounceAnim()
	{
		if (m_BallVisuals != null)
		{
			m_BallVisuals.localScale = Vector3.one;
		}
		if (m_WallBounceParticles != null)
		{
			m_WallBounceParticles.Stop();
		}
		if (m_WallBounceAnimCoroutine != null)
		{
			StopCoroutine(m_WallBounceAnimCoroutine);
			m_WallBounceAnimCoroutine = null;
		}
	}

	private void PlayMoveRotationAnim()
	{
		if (m_MoveRotationAnimCoroutine != null)
		{
			StopCoroutine(m_MoveRotationAnimCoroutine);
			m_MoveRotationAnimCoroutine = null;
		}
		IEnumerator routine = Cor_MoveRotationAnim();
		Coroutine moveRotationAnimCoroutine = StartCoroutine(routine);
		m_MoveRotationAnimCoroutine = moveRotationAnimCoroutine;
	}

	[IteratorStateMachine(typeof(_003CCor_MoveRotationAnim_003Ed__106))]
	private IEnumerator Cor_MoveRotationAnim()
	{
		return new _003CCor_MoveRotationAnim_003Ed__106(0)
		{
			_003C_003E4__this = this
		};
	}

	private void FinishMoveRotationAnim()
	{
		if (m_MoveRotationAnimCoroutine != null)
		{
			StopCoroutine(m_MoveRotationAnimCoroutine);
			m_MoveRotationAnimCoroutine = null;
		}
	}
}
