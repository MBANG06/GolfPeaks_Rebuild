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
		public _003CCor_MoveRotationAnim_003Ed__106(int _003C_003E1__state)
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
		public _003CCor_WallBounceAnim_003Ed__103(int _003C_003E1__state)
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
		public _003CExecuteActionQueue_003Ed__91(int _003C_003E1__state)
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

	private static readonly Vector2 SHADOW_SCALE_RANGE;

	private const float BALL_ROTATION_DELAY = 0.15f;

	private const float BALL_ROTATION_OFFSET = 30f;

	public BallAimVisual AimVisual => null;

	public EDirection Direction { get; set; }

	public int Air { get; set; }

	public int Roll { get; set; }

	public bool InAir { get; private set; }

	public bool IsLanding => false;

	public bool IsOutOfBounds { get; private set; }

	public bool JustBouncedOffWall { get; private set; }

	public ABlock CurrentLogicBlock
	{
		get
		{
			return null;
		}
		set
		{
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
	}

	public void Uninitialize()
	{
	}

	public void ForcePosition(ABlock block, bool forcePrev = true)
	{
	}

	public void SetVisualPosition(Vector3 rootPos, float elvRatio)
	{
	}

	public void SetShadowScale(float ratio)
	{
	}

	public void SetShadowVisibility(bool set)
	{
	}

	public void Launch(Card card, EDirection dir)
	{
	}

	public void AddAction(AAction action)
	{
	}

	public bool CancelExecution()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CExecuteActionQueue_003Ed__91))]
	private IEnumerator ExecuteActionQueue()
	{
		return null;
	}

	private void FinishExecution()
	{
	}

	public void ConsumeMove()
	{
	}

	public void AbsorbMove()
	{
	}

	public void SetOutOfBounds(bool set)
	{
	}

	public void CreateNewTrail()
	{
	}

	public void UnparentCurrentTrail()
	{
	}

	public void ClearActiveTrails()
	{
	}

	public void SetCurrentTerrainType(EBlockTerrainType type)
	{
	}

	public void SetCurrentTerrainType(EBlockTerrainType type, int air, bool isLanding)
	{
	}

	public void StopTerrainTypeSounds()
	{
	}

	public void PlayWallBounceAnim(EDirection dir)
	{
	}

	[IteratorStateMachine(typeof(_003CCor_WallBounceAnim_003Ed__103))]
	private IEnumerator Cor_WallBounceAnim(bool useX)
	{
		return null;
	}

	private void ResetWallBounceAnim()
	{
	}

	private void PlayMoveRotationAnim()
	{
	}

	[IteratorStateMachine(typeof(_003CCor_MoveRotationAnim_003Ed__106))]
	private IEnumerator Cor_MoveRotationAnim()
	{
		return null;
	}

	private void FinishMoveRotationAnim()
	{
	}
}
