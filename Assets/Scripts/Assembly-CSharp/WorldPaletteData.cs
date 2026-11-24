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
		for (int i = 0; i < TerrainPalettes.Count; i++)
		{
			TerrainTypePaletteData terrainTypePaletteData = TerrainPalettes[i];
			if (terrainTypePaletteData != null && terrainTypePaletteData.TerrainType == type)
			{
				return terrainTypePaletteData;
			}
		}
		return null;
	}

	public WorldPaletteData()
	{
		BackgroundColor = Color.white;
		TerrainPalettes = new List<TerrainTypePaletteData>();
		CardColor = Color.green;
		CardFrameColor = Color.green;
		CardInvalidColor = Color.cyan;
		ButtonBackColor = Color.cyan;
		ButtonFrontColor = Color.cyan;
		ButtonIconColor = Color.cyan;
		GamepadIconColor = Color.cyan;
		LevelTextColor = Color.cyan;
	}
}