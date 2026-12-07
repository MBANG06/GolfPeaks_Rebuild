using System.Collections.Generic;
using UnityEngine;
using System;
[CreateAssetMenu(fileName = "NewPalette", menuName = "GolfPeaks/New Palette", order = 3)]
public class TerrainTypePaletteData : ScriptableObject
{
	public EBlockTerrainType TerrainType;

	public Color TopColorLow;

	public Color TopColorHigh;

	public Color SideColor;

	public List<Color> AdditionalColors;

	public Color GetAdditionalColor(int i)
	{
		if (i >= 0 && i < AdditionalColors.Count)
		{
			return AdditionalColors[i];
		}
		return Color.white;
	}

	public TerrainTypePaletteData()
	{
		TopColorLow = new Color(0.2f, 0.8f, 0.2f, 1f);
		TopColorHigh = new Color(0.3f, 0.9f, 0.3f, 1f);
		SideColor = new Color(0.1f, 0.4f, 0.1f, 1f);
		AdditionalColors = new List<Color> { Color.white };
	}
}