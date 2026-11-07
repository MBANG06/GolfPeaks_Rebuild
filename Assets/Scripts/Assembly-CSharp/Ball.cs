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

	public BallAimVisual AimVisual 	{
		get
		{
			return m_AimVisual;
		}
	}

	public EDirection Direction { get; set; }

	public int Air { get; set; }

	public int Roll { get; set; }

	public bool InAir { get; private set; }

	public bool IsLanding 	=> false;
	public bool IsOutOfBounds { get; private set; }

	public bool JustBouncedOffWall { get; private set; }

	public ABlock CurrentLogicBlock
{		get
		{
			return m_CurrentLogicBlock;
		}
		set
		{
			m_CurrentLogicBlock = value;
			PrevLogicBlock = m_CurrentLogicBlock;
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
		//IL_001d: Expected I4, but got I8
		//IL_001d: Expected I4, but got I8
		SetCurrentTerrainType(EBlockTerrainType.None, -1, isLanding: true);
		Vector3 localScale = m_ShadowTransform.localScale;
		Vector3 initialShadowScale = default;
		m_InitialShadowScale = initialShadowScale;
		ForcePosition(block);
		Air = 0;
		Roll = 0;
		GameObject gameObject = m_TrailTemplate.gameObject;
		gameObject.SetActive(value: false);
		UnparentCurrentTrail();
	}

	public void Uninitialize()
	{
		GolfManager.StopSFX(ESFXType.IceSlide);
		GolfManager.StopSFX(ESFXType.Conveyor);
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
		GameObject gameObject = m_ShadowTransform.gameObject;
		gameObject.SetActive(set);
	}

	public void Launch(Card card, EDirection dir)
	{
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
		}
		bool flag = m_ActionQueueCoroutine == null;
		return !flag;
	}

	[IteratorStateMachine(typeof(_003CExecuteActionQueue_003Ed__91))]
	private IEnumerator ExecuteActionQueue()
	{
		return null;
	}

	private void FinishExecution()
	{
		//IL_006c: Expected I4, but got I8
		//IL_006c: Expected I4, but got I8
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
	}

	public void AbsorbMove()
	{
		Air = 0;
		Roll = 0;
	}

	public void SetOutOfBounds(bool set)
	{
	}

	public void CreateNewTrail()
	{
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
	}

	public void SetCurrentTerrainType(EBlockTerrainType type)
	{
		//IL_001d: Expected I4, but got I8
		//IL_001d: Expected I4, but got I8
		SetCurrentTerrainType(EBlockTerrainType.None, -1, isLanding: true);
	}

	public void SetCurrentTerrainType(EBlockTerrainType type, int air, bool isLanding)
	{
		if (CurrentTerrainType == type && !isLanding)
		{
			return;
		}
		ESFXType type2;
		if (CurrentTerrainType != EBlockTerrainType.Ice)
		{
			if (CurrentTerrainType != EBlockTerrainType.Conveyor)
			{
				goto IL_009b;
			}
			type2 = ESFXType.Conveyor;
		}
		else
		{
			type2 = ESFXType.IceSlide;
		}
		GolfManager.StopSFX(type2);
		goto IL_009b;
		IL_009b:
		CurrentTerrainType = type;
		if (air < 1 || isLanding)
		{
			ESFXType type3;
			switch (type)
			{
			case EBlockTerrainType.Ice:
				type3 = ESFXType.IceSlide;
				break;
			default:
				return;
			case EBlockTerrainType.Conveyor:
				type3 = ESFXType.Conveyor;
				break;
			}
			GolfManager.PlaySFX(type3);
		}
	}

	public void StopTerrainTypeSounds()
	{
		GolfManager.StopSFX(ESFXType.IceSlide);
		GolfManager.StopSFX(ESFXType.Conveyor);
	}

	public void PlayWallBounceAnim(EDirection dir)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_0053: Expected Obj, but got I8
		ResetWallBounceAnim();
		m_WallBounceParticles.Play();
		object obj = dir + 1;
		if (obj != null)
		{
			object obj2 = (long)dir & 0xFFFFFFFDL;
			bool useX = obj2 == null;
			IEnumerator routine = Cor_WallBounceAnim(useX);
			Coroutine wallBounceAnimCoroutine = StartCoroutine(routine);
			m_WallBounceAnimCoroutine = wallBounceAnimCoroutine;
		}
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
		return null;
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
