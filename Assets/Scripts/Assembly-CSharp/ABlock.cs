using System;
using System.Collections.Generic;
using LSTools;
using UnityEngine;
using System.Runtime.CompilerServices;using GolfEditor;
public abstract class ABlock : CachedMonoBehaviour
{
	[SerializeField]
	private BlockMesh m_BlockMeshPrefab;

	[SerializeField]
	private List<ABlockRenderer> m_Renderers;

	[SerializeField]
	private int m_VisualElevationOffset;

	[SerializeField]
	private bool m_IsSloped;

	[SerializeField]
	private EBlockTerrainType m_TerrainType;

	[SerializeField]
	private TerrainTypePaletteData m_DefaultPaletteData;

	[NonSerialized]
	private TerrainTypePaletteData m_OverridePaletteData;

	[SerializeField]
	[Header("Editor")]
	private Sprite m_EditorSprite;

	[NonSerialized]
	private BlockMesh m_BlockMesh;

	public const float BLOCK_SIZE = 1f;

	public const float BLOCK_ELEVATION = 0.5f;

	public const float BLOCK_HALF_SIZE = 0.5f;

	public const float BLOCK_ELEVATION_SORTING_MOD = 2f;

	public const float BALL_BASE_OFFSET = 0.1f;

	public const float BALL_ROLL_POS = 0f;

	public const float BALL_AIR_POS = 0.5f;

	public const int BALL_AIR_EXTRA_ELEVATION = 3;

	public bool IsSloped 	{
		get
		{
			return m_IsSloped;
		}
	}

	public BlockData Data { get; private set; }

	public int X 	=> 0;
	public int Y => 0;

	public EBlockTerrainType TerrainType 	{
		get
		{
			return m_TerrainType;
		}
	}

	public TerrainTypePaletteData PaletteData => null;

	public Sprite EditorSprite 	{
		get
		{
			return m_EditorSprite;
		}
	}

	public virtual bool CanBeSafe 	{
		get
		{
			return true;
		}
	}

	public virtual bool IsHole 	{
		get
		{
			return false;
		}
	}

	public virtual bool AvoidBounceWhenLanding 	{
		get
		{
			return false;
		}
	}

	public Level Level { get; private set; }

	public void Initialize(BlockData data, Level level)
	{
	}

	protected virtual void HandleInitialization()
	{
	}

	public void SecondInitialization()
	{
	}

	protected virtual void HandleSecondInitialization()
	{
	}

	public void Uninitialize()
	{
		if (m_BlockMesh != null)
		{
			UninitializeVisuals();
			UnityEngine.Object.Destroy(m_BlockMesh);
		}
	}

	private void UninitializeVisuals()
	{
	}

	public void Enter(Ball ball)
	{
	}

	protected virtual void HandleEnter(Ball ball)
	{
	}

	public void Exit(Ball ball)
	{
	}

	protected virtual void HandleExit(Ball ball)
	{
	}

	public void Reset()
	{
	}

	protected virtual void HandleReset()
	{
	}

	public int GetVisualElevation()
	{
		return 0;
	}

	public float GetElevationOffset()
	{
		return 0f;
	}

	public float GetElevationSortingOffset()
	{
		return 0f;
	}

	public Vector3 GetBallRootMidPosition()
	{
		return default;
	}

	public Vector3 GetBallRootCornerPosition(EDirection dir)
	{
		return default;
	}

	public float GetBallVisualElevation(bool isAir = false)
	{
		return 0f;
	}

	public ABlock GetNeighborBlock(EDirection dir)
	{
		if (Level != null)
		{
			return Level.GetBlockInDirection(this, dir);
		}
		return (ABlock)(object)new NullReferenceException();
	}

	public virtual bool CheckElevationDifference(ABlock block, EDirection direction)
	{
		return false;
	}

	public Color GetAdditionalColor()
	{
		return default;
	}
}
