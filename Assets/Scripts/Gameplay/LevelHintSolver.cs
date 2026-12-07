using System;
using System.Collections.Generic;
using UnityEngine;

public static class LevelHintSolver
{
	public enum EBlockKind : byte
	{
		Grass = 0,
		Start = 1,
		End = 2,
		Ice = 3,
		BrokenIce = 4,
		Sand = 5,
		Water = 6,
		Quicksand = 7,
		Hole = 8,
		Void = 9,
		Ramp = 10,
		Spring = 11,
		Portal = 12,
		Conveyor = 13,
		Diagonal = 14,
		DiagonalIce = 15
	}

	public struct SimBlock
	{
		public EBlockKind Kind;

		public int Elevation;

		public EDirection Direction;

		public bool IsSloped;

		public bool CanBeSafe;

		public int PortalTargetX;

		public int PortalTargetY;

		public bool HasPortalTarget => PortalTargetX >= 0 && PortalTargetY >= 0;
	}

	public sealed class SimBoard
	{
		public readonly int Width;

		public readonly int Height;

		public readonly SimBlock[,] Blocks;

		public SimBoard(int width, int height)
		{
			Width = width;
			Height = height;
			Blocks = new SimBlock[width, height];
		}

		public static SimBoard FromLevel(Level level)
		{
			if (level == null || level.Blocks == null)
			{
				return null;
			}
			int w = level.XSize;
			int h = level.YSize;
			SimBoard board = new SimBoard(w, h);
			Dictionary<int, List<Vector2Int>> portalsByAdditional = new Dictionary<int, List<Vector2Int>>();

			for (int y = 0; y < h; y++)
			{
				for (int x = 0; x < w; x++)
				{
					ABlock b = level.Blocks[x, y];
					SimBlock sb = new SimBlock
					{
						Kind = ClassifyBlock(b),
						Elevation = b != null ? b.Data.Elevation : -6,
						Direction = b != null ? b.Data.Direction : EDirection.NW,
						IsSloped = b != null && b.IsSloped,
						CanBeSafe = b != null && b.CanBeSafe,
						PortalTargetX = -1,
						PortalTargetY = -1
					};
					board.Blocks[x, y] = sb;
					if (sb.Kind == EBlockKind.Portal && b != null)
					{
						if (!portalsByAdditional.TryGetValue(b.Data.Additional, out List<Vector2Int> list))
						{
							list = new List<Vector2Int>();
							portalsByAdditional[b.Data.Additional] = list;
						}
						list.Add(new Vector2Int(x, y));
					}
				}
			}

			LinkPortals(board, portalsByAdditional);
			return board;
		}

		public static SimBoard FromLevelData(LevelData levelData, BlockList blockList, out Vector2Int startPos)
		{
			startPos = Vector2Int.zero;
			if (levelData == null || blockList == null || string.IsNullOrEmpty(levelData.Level))
			{
				return null;
			}
			int voidIndex = -1;
			for (int i = 0; i < blockList.Blocks.Count; i++)
			{
				if (blockList.Blocks[i] is VoidBlock)
				{
					voidIndex = i;
					break;
				}
			}
			if (voidIndex < 0)
			{
				voidIndex = 0;
			}

			string[] rawLines = levelData.Level.Split('\n');
			List<string> lines = new List<string>(rawLines.Length);
			for (int i = 0; i < rawLines.Length; i++)
			{
				string trimmed = rawLines[i].Trim('\r');
				if (!string.IsNullOrEmpty(trimmed))
				{
					lines.Add(trimmed);
				}
			}
			if (lines.Count == 0)
			{
				return null;
			}

			int innerW = lines[0].Split(';').Length;
			int w = innerW + 2;
			int h = lines.Count + 2;
			SimBoard board = new SimBoard(w, h);
			Dictionary<int, List<Vector2Int>> portalsByAdditional = new Dictionary<int, List<Vector2Int>>();
			bool hasStart = false;

			for (int y = 0; y < h; y++)
			{
				string[] cols = (y > 0 && y <= lines.Count) ? lines[y - 1].Split(';') : null;
				for (int x = 0; x < w; x++)
				{
					BlockData bd;
					if (cols == null || x == 0 || x == w - 1 || (x - 1) >= cols.Length)
					{
						bd = new BlockData(x, y, voidIndex, -6, EDirection.NW, 0);
					}
					else
					{
						bd = new BlockData(x, y, cols[x - 1].Split(','));
					}
					ABlock prefab = (bd.Type >= 0 && bd.Type < blockList.Blocks.Count) ? blockList.Blocks[bd.Type] : null;
					EBlockKind kind = ClassifyBlock(prefab);
					SimBlock sb = new SimBlock
					{
						Kind = kind,
						Elevation = bd.Elevation,
						Direction = bd.Direction,
						IsSloped = prefab != null && prefab.IsSloped,
						CanBeSafe = prefab != null && prefab.CanBeSafe,
						PortalTargetX = -1,
						PortalTargetY = -1
					};
					board.Blocks[x, y] = sb;
					if (kind == EBlockKind.Start && !hasStart)
					{
						startPos = new Vector2Int(x, y);
						hasStart = true;
					}
					if (kind == EBlockKind.Portal)
					{
						if (!portalsByAdditional.TryGetValue(bd.Additional, out List<Vector2Int> list))
						{
							list = new List<Vector2Int>();
							portalsByAdditional[bd.Additional] = list;
						}
						list.Add(new Vector2Int(x, y));
					}
				}
			}

			LinkPortals(board, portalsByAdditional);
			return board;
		}

		private static void LinkPortals(SimBoard board, Dictionary<int, List<Vector2Int>> portalsByAdditional)
		{
			foreach (KeyValuePair<int, List<Vector2Int>> kvp in portalsByAdditional)
			{
				List<Vector2Int> list = kvp.Value;
				if (list.Count < 2)
				{
					continue;
				}
				Vector2Int a = list[0];
				Vector2Int b = list[1];
				SimBlock sa = board.Blocks[a.x, a.y];
				sa.PortalTargetX = b.x;
				sa.PortalTargetY = b.y;
				board.Blocks[a.x, a.y] = sa;

				SimBlock sb = board.Blocks[b.x, b.y];
				sb.PortalTargetX = a.x;
				sb.PortalTargetY = a.y;
				board.Blocks[b.x, b.y] = sb;
			}
		}

		private static EBlockKind ClassifyBlock(ABlock block)
		{
			if (block == null) return EBlockKind.Void;
			if (block is EndBlock) return EBlockKind.End;
			if (block is StartBlock) return EBlockKind.Start;
			if (block is BrokenIceBlock) return EBlockKind.BrokenIce;
			if (block is DiagonalIceBlock) return EBlockKind.DiagonalIce;
			if (block is DiagonalBlock) return EBlockKind.Diagonal;
			if (block is IceBlock) return EBlockKind.Ice;
			if (block is SandBlock) return EBlockKind.Sand;
			if (block is WaterBlock) return EBlockKind.Water;
			if (block is QuicksandBlock) return EBlockKind.Quicksand;
			if (block is HoleBlock) return EBlockKind.Hole;
			if (block is VoidBlock) return EBlockKind.Void;
			if (block is RampBlock) return EBlockKind.Ramp;
			if (block is SpringBlock) return EBlockKind.Spring;
			if (block is PortalBlock) return EBlockKind.Portal;
			if (block is ConveyorBlock) return EBlockKind.Conveyor;
			return EBlockKind.Grass;
		}
	}

	public readonly struct HintResult
	{
		public readonly bool Found;

		public readonly int CardIndex;

		public readonly EDirection Direction;

		public HintResult(bool found, int cardIndex, EDirection direction)
		{
			Found = found;
			CardIndex = cardIndex;
			Direction = direction;
		}

		public static HintResult NotFound => new HintResult(false, -1, EDirection.None);
	}

	private readonly struct SearchNode
	{
		public readonly byte X;

		public readonly byte Y;

		public readonly uint UsedMask;

		public readonly sbyte FirstCardIndex;

		public readonly EDirection FirstDirection;

		public SearchNode(byte x, byte y, uint usedMask, sbyte firstCardIndex, EDirection firstDirection)
		{
			X = x;
			Y = y;
			UsedMask = usedMask;
			FirstCardIndex = firstCardIndex;
			FirstDirection = firstDirection;
		}
	}

	private static readonly EDirection[] ALL_DIRECTIONS =
	{
		EDirection.NW,
		EDirection.NE,
		EDirection.SE,
		EDirection.SW
	};

	public static HintResult Solve(Level level, IReadOnlyList<Card> remainingCards, int maxStates = 60000)
	{
		if (level == null || level.Ball == null || level.Ball.CurrentLogicBlock == null || remainingCards == null || remainingCards.Count == 0)
		{
			return HintResult.NotFound;
		}
		SimBoard board = SimBoard.FromLevel(level);
		ABlock ballBlock = level.Ball.CurrentLogicBlock;
		return Solve(board, new Vector2Int(ballBlock.X, ballBlock.Y), remainingCards, maxStates);
	}

	public static HintResult Solve(SimBoard board, Vector2Int ballPos, IReadOnlyList<Card> remainingCards, int maxStates = 60000)
	{
		if (board == null || remainingCards == null || remainingCards.Count == 0)
		{
			return HintResult.NotFound;
		}
		if (board.Width <= 0 || board.Height <= 0 || board.Width > 256 || board.Height > 256)
		{
			return HintResult.NotFound;
		}
		if (ballPos.x < 0 || ballPos.x >= board.Width || ballPos.y < 0 || ballPos.y >= board.Height || ballPos.x > 255 || ballPos.y > 255)
		{
			return HintResult.NotFound;
		}
		if (remainingCards.Count > 30)
		{
			return HintResult.NotFound;
		}

		Queue<SearchNode> queue = new Queue<SearchNode>(256);
		HashSet<ulong> visited = new HashSet<ulong>();

		SearchNode root = new SearchNode((byte)ballPos.x, (byte)ballPos.y, 0u, -1, EDirection.None);
		queue.Enqueue(root);
		visited.Add(PackState(root.X, root.Y, root.UsedMask));

		int cardCount = remainingCards.Count;
		int expanded = 0;

		while (queue.Count > 0 && expanded < maxStates)
		{
			SearchNode curr = queue.Dequeue();
			expanded++;

			for (int ci = 0; ci < cardCount; ci++)
			{
				uint bit = 1u << ci;
				if ((curr.UsedMask & bit) != 0)
				{
					continue;
				}
				Card card = remainingCards[ci];
				if (card == null || (card.Air <= 0 && card.Roll <= 0))
				{
					continue;
				}
				if (IsDuplicateCardShape(remainingCards, curr.UsedMask, ci))
				{
					continue;
				}

				uint nextMask = curr.UsedMask | bit;
				for (int di = 0; di < 4; di++)
				{
					EDirection dir = ALL_DIRECTIONS[di];
					SimulateMove(board, new Vector2Int(curr.X, curr.Y), card, dir, out Vector2Int endPos, out bool won, out bool outOfBounds);
					if (outOfBounds)
					{
						continue;
					}

					sbyte firstIdx = curr.FirstCardIndex >= 0 ? curr.FirstCardIndex : (sbyte)ci;
					EDirection firstDir = curr.FirstCardIndex >= 0 ? curr.FirstDirection : dir;

					if (won)
					{
						return new HintResult(true, firstIdx, firstDir);
					}

					ulong packed = PackState((byte)endPos.x, (byte)endPos.y, nextMask);
					if (visited.Add(packed))
					{
						queue.Enqueue(new SearchNode((byte)endPos.x, (byte)endPos.y, nextMask, firstIdx, firstDir));
					}
				}
			}
		}

		return HintResult.NotFound;
	}

	private static bool IsDuplicateCardShape(IReadOnlyList<Card> cards, uint usedMask, int index)
	{
		Card target = cards[index];
		for (int i = 0; i < index; i++)
		{
			if ((usedMask & (1u << i)) != 0)
			{
				continue;
			}
			Card other = cards[i];
			if (other != null && other.Air == target.Air && other.Roll == target.Roll)
			{
				return true;
			}
		}
		return false;
	}

	private static ulong PackState(byte x, byte y, uint usedMask)
	{
		return ((ulong)usedMask << 16) | ((ulong)y << 8) | x;
	}

	public static void SimulateMove(SimBoard board, Vector2Int startPos, Card card, EDirection initialDir, out Vector2Int endPos, out bool won, out bool outOfBounds)
	{
		won = false;
		outOfBounds = false;
		endPos = startPos;

		int x = startPos.x;
		int y = startPos.y;
		int lastSafeX = x;
		int lastSafeY = y;

		EDirection dir = initialDir;
		int air = card.Air;
		int roll = card.Roll;
		bool inAir = false;
		bool justBounced = false;

		for (int step = 0; step <= 998; step++)
		{
			if (air <= 0)
			{
				if (roll < 1)
				{
					break;
				}
				SimBlock safeCandidate = board.Blocks[x, y];
				if (!safeCandidate.IsSloped && safeCandidate.CanBeSafe)
				{
					lastSafeX = x;
					lastSafeY = y;
				}
			}

			SimBlock curr = board.Blocks[x, y];
			if (curr.Kind == EBlockKind.Sand)
			{
				if (air <= 0)
				{
					roll = 0;
				}
			}
			else if (curr.Kind == EBlockKind.Diagonal || curr.Kind == EBlockKind.DiagonalIce)
			{
				if (air <= 0)
				{
					dir = GetDiagonalReflectedDirection(curr.Direction, dir);
				}
			}

			inAir = air > 0;
			if (air > 0 || roll > 0)
			{
				GetOffsetInDirection(dir, out int ox, out int oy);
				int nx = Mathf.Clamp(x + ox, 0, board.Width - 1);
				int ny = Mathf.Clamp(y + oy, 0, board.Height - 1);
				SimBlock next = board.Blocks[nx, ny];

				if (!inAir && !CheckElevationDifference(curr, next, dir))
				{
					nx = x;
					ny = y;
					next = curr;
					dir = DirectionHelper.GetReverseDirection(dir);
					justBounced = true;
				}

				x = nx;
				y = ny;

				if (air >= 1)
				{
					air--;
				}
				else
				{
					roll--;
				}

				switch (next.Kind)
				{
					case EBlockKind.End:
						if (air < 1 && (inAir || roll < 1))
						{
							air = 0;
							roll = 0;
							won = true;
							endPos = new Vector2Int(x, y);
							return;
						}
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						break;

					case EBlockKind.Void:
						outOfBounds = true;
						return;

					case EBlockKind.Hole:
						if (air < 1)
						{
							outOfBounds = true;
							return;
						}
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						break;

					case EBlockKind.Water:
						if (!(inAir && air > 0))
						{
							air = 0;
							roll = 0;
							x = lastSafeX;
							y = lastSafeY;
						}
						else
						{
							ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						}
						break;

					case EBlockKind.Quicksand:
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						if (air == 0 && roll == 0)
						{
							outOfBounds = true;
							return;
						}
						break;

					case EBlockKind.BrokenIce:
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						if (!inAir || air > 0)
						{
							if (ShouldIceSlide(justBounced, inAir, air, roll))
							{
								roll++;
							}
						}
						else
						{
							outOfBounds = true;
							return;
						}
						break;

					case EBlockKind.Ice:
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						if (ShouldIceSlide(justBounced, inAir, air, roll))
						{
							roll++;
						}
						break;

					case EBlockKind.DiagonalIce:
						if (ShouldIceSlide(justBounced, inAir, air, roll))
						{
							roll++;
						}
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						break;

					case EBlockKind.Sand:
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						if (!inAir && roll >= 1)
						{
							roll = 0;
						}
						break;

					case EBlockKind.Ramp:
						if (air <= 0 && roll > 1)
						{
							air = roll;
							roll = 0;
						}
						else
						{
							ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						}
						break;

					case EBlockKind.Spring:
						if (air > 0)
						{
							ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						}
						else if (roll >= 1)
						{
							lastSafeX = x;
							lastSafeY = y;
							air = roll;
							roll = 0;
						}
						break;

					case EBlockKind.Portal:
						if (next.HasPortalTarget && air < 1 && (inAir || roll < 1))
						{
							x = next.PortalTargetX;
							y = next.PortalTargetY;
						}
						else
						{
							ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						}
						break;

					case EBlockKind.Conveyor:
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						if (air == 0 && roll == 0)
						{
							roll = 1;
							dir = next.Direction;
						}
						break;

					default:
						ApplyBaseSlope(next, inAir, ref dir, ref roll, air);
						break;
				}

				justBounced = false;
			}
		}

		endPos = new Vector2Int(x, y);
	}

	private static void ApplyBaseSlope(in SimBlock block, bool inAir, ref EDirection dir, ref int roll, int air)
	{
		if (block.IsSloped && air < 1 && (roll < 1 || dir != block.Direction || inAir))
		{
			dir = DirectionHelper.GetReverseDirection(block.Direction);
			if (roll < 1)
			{
				roll++;
			}
		}
	}

	private static bool ShouldIceSlide(bool justBounced, bool inAir, int air, int roll)
	{
		return !justBounced && (!inAir || air < 1) && roll == 0;
	}

	private static bool CheckElevationDifference(in SimBlock from, in SimBlock to, EDirection dir)
	{
		if (to.Kind == EBlockKind.Hole || to.Kind == EBlockKind.Void)
		{
			return true;
		}
		if (from.Elevation < to.Elevation && (to.Elevation - from.Elevation != 1 || !to.IsSloped || to.Direction != dir))
		{
			return false;
		}
		if (to.Kind == EBlockKind.Diagonal || to.Kind == EBlockKind.DiagonalIce)
		{
			if (from.Elevation == to.Elevation || (from.Elevation - 1 == to.Elevation && from.IsSloped))
			{
				return CheckDiagonalAllowedDirection(to.Direction, dir);
			}
		}
		return true;
	}

	private static bool CheckDiagonalAllowedDirection(EDirection blockDir, EDirection ballDir)
	{
		return blockDir switch
		{
			EDirection.NW => ballDir == EDirection.NW || ballDir == EDirection.NE,
			EDirection.NE => ballDir == EDirection.NE || ballDir == EDirection.SE,
			EDirection.SE => ballDir == EDirection.SE || ballDir == EDirection.SW,
			EDirection.SW => ballDir == EDirection.NW || ballDir == EDirection.SW,
			_ => false
		};
	}

	private static EDirection GetDiagonalReflectedDirection(EDirection blockDir, EDirection ballDir)
	{
		switch (blockDir)
		{
			case EDirection.NW:
				if (ballDir == EDirection.NW) return EDirection.SW;
				if (ballDir == EDirection.NE) return EDirection.SE;
				break;
			case EDirection.NE:
				if (ballDir == EDirection.NE) return EDirection.NW;
				if (ballDir == EDirection.SE) return EDirection.SW;
				break;
			case EDirection.SE:
				if (ballDir == EDirection.SE) return EDirection.NE;
				if (ballDir == EDirection.SW) return EDirection.NW;
				break;
			case EDirection.SW:
				if (ballDir == EDirection.NW) return EDirection.NE;
				if (ballDir == EDirection.SW) return EDirection.SE;
				break;
		}
		return ballDir;
	}

	private static void GetOffsetInDirection(EDirection dir, out int ox, out int oy)
	{
		switch (dir)
		{
			case EDirection.NW:
				ox = -1;
				oy = 0;
				break;
			case EDirection.NE:
				ox = 0;
				oy = -1;
				break;
			case EDirection.SE:
				ox = 1;
				oy = 0;
				break;
			case EDirection.SW:
				ox = 0;
				oy = 1;
				break;
			default:
				ox = 0;
				oy = 0;
				break;
		}
	}
}
