using System.Collections.Generic;
using UnityEngine;
using System;
[CreateAssetMenu(fileName = "NewWorldPalette", menuName = "GolfPeaks/New World Palette", order = 4)]
public class WorldPaletteData : ScriptableObject
{
	[Header("Environment")]
	public Color BackgroundColor;

	public List<TerrainTypePaletteData> TerrainPalettes;

	[Header("UI")]
	public Color CardColor;

	public Color CardFrameColor;

	public Color CardInvalidColor;

	[Space]
	public Color ButtonBackColor;

	public Color ButtonFrontColor;

	public Color ButtonIconColor;

	public Color GamepadIconColor;

	public Color LevelTextColor;

	public TerrainTypePaletteData GetTerrainPalette(EBlockTerrainType type)
	{
		return null;
	}
}
