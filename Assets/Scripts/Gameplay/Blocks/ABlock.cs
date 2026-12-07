using System;
using System.Collections.Generic;
using LSTools;
using UnityEngine;
using System.Runtime.CompilerServices;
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

	public int X 	=> Data.X;
	public int Y => Data.Y;

	public EBlockTerrainType TerrainType 	{
		get
		{
			return m_TerrainType;
		}
	}

	public TerrainTypePaletteData PaletteData => (m_OverridePaletteData != null) ? m_OverridePaletteData : m_DefaultPaletteData;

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
		Data = data;
		Level = level;
		if (level != null && level.Data != null)
		{
			WorldPaletteData palette = level.Data.GetPalette();
			if (palette != null)
			{
				m_OverridePaletteData = palette.GetTerrainPalette(m_TerrainType);
			}
		}
		int xSize = level.XSize;
		int ySize = level.YSize;
		Transform.localPosition = new Vector3((float)Data.X - ((float)xSize - 1f) * 0.5f, (float)(m_VisualElevationOffset + Data.Elevation) * 0.5f, ((float)ySize - 1f) * 0.5f - (float)Data.Y);
		Transform.localRotation = Quaternion.Euler(0f, (float)((int)Data.Direction * 90), 0f);
		if (m_BlockMeshPrefab != null)
		{
			m_BlockMesh = UnityEngine.Object.Instantiate(m_BlockMeshPrefab, Transform);
			m_BlockMesh.transform.position = Transform.position;
		}
		HandleInitialization();
	}

	protected virtual void HandleInitialization()
	{
	}

	public void SecondInitialization()
	{
		if (m_Renderers != null)
		{
			foreach (ABlockRenderer renderer in m_Renderers)
			{
				if (renderer != null)
				{
					renderer.Initialize(this);
				}
			}
		}
		if (m_BlockMesh != null)
		{
			m_BlockMesh.Initialize(this, Level);
		}
		HandleSecondInitialization();
	}

	protected virtual void HandleSecondInitialization()
	{
	}

	public void Uninitialize()
	{
		UninitializeVisuals();
		if (m_BlockMesh != null)
		{
			UnityEngine.Object.Destroy(m_BlockMesh.gameObject);
			m_BlockMesh = null;
		}
	}

	private void UninitializeVisuals()
	{
		if (m_BlockMesh != null)
		{
			m_BlockMesh.Uninitialize();
		}
		if (m_Renderers != null)
		{
			foreach (ABlockRenderer renderer in m_Renderers)
			{
				if (renderer != null)
				{
					renderer.Uninitialize();
				}
			}
		}
	}

	public void Enter(Ball ball)
	{
		ABlock currentLogicBlock = ball.CurrentLogicBlock;
		ball.CurrentLogicBlock = this;
		ball.PrevLogicBlock = currentLogicBlock;
		ball.ConsumeMove();
		HandleEnter(ball);
	}

	protected virtual void HandleEnter(Ball ball)
	{
		EnterMoveAction action = new EnterMoveAction(this, ball);
		ball.AddAction(action);
		if (m_IsSloped && ball.Air < 1 && (ball.Roll < 1 || ball.Direction != Data.Direction || ball.InAir))
		{
			ball.Direction = DirectionHelper.GetReverseDirection(Data.Direction);
			if (ball.Roll < 1)
			{
				ball.Roll++;
			}
		}
	}

	public void Exit(Ball ball)
	{
		HandleExit(ball);
	}

	protected virtual void HandleExit(Ball ball)
	{
		ExitMoveAction action = new ExitMoveAction(this, ball);
		ball.AddAction(action);
	}

	public void Reset()
	{
		HandleReset();
	}

	protected virtual void HandleReset()
	{
	}

	public int GetVisualElevation()
	{
		return m_VisualElevationOffset + Data.Elevation;
	}

	public float GetElevationOffset()
	{
		return (float)(m_VisualElevationOffset + Data.Elevation) * 0.5f;
	}

	public float GetElevationSortingOffset()
	{
		float num = GetElevationOffset();
		return num + num;
	}

	public Vector3 GetBallRootMidPosition()
	{
		return Transform.position;
	}

	public Vector3 GetBallRootCornerPosition(EDirection dir)
	{
		Vector3 position = Transform.position;
		float num = 0f;
		float num2 = 0f;
		switch (dir)
		{
		case EDirection.NW:
			num = -0.5f;
			break;
		case EDirection.NE:
			num2 = 0.5f;
			break;
		case EDirection.SE:
			num = 0.5f;
			break;
		case EDirection.SW:
			num2 = -0.5f;
			break;
		}
		float num3 = position.y + 0.1f;
		if (m_IsSloped)
		{
			if (DirectionHelper.GetReverseDirection(dir) == Data.Direction)
			{
				num3 -= 0.5f;
			}
			else if (Data.Direction != dir)
			{
				num3 -= 0.25f;
			}
		}
		return new Vector3(position.x + num, num3, position.z + num2);
	}

	public float GetBallVisualElevation(bool isAir = false)
	{
		if (!isAir || Level == null || Level.Ball == null || Level.Ball.CurrentVisualBlock == null)
		{
			return 0f;
		}
		ABlock currentVisualBlock = Level.Ball.CurrentVisualBlock;
		return 0.5f + currentVisualBlock.GetElevationOffset() - GetElevationOffset();
	}

	public ABlock GetNeighborBlock(EDirection dir)
	{
		return Level != null ? Level.GetBlockInDirection(this, dir) : null;
	}

	public virtual bool CheckElevationDifference(ABlock block, EDirection direction)
	{
		if (block == null)
		{
			return false;
		}
		if (block.Data.Elevation < Data.Elevation && (Data.Elevation - block.Data.Elevation != 1 || !m_IsSloped || Data.Direction != direction))
		{
			return false;
		}
		return true;
	}

	public Color GetAdditionalColor()
	{
		return PaletteData != null ? PaletteData.GetAdditionalColor(Data.Additional) : Color.white;
	}
}
