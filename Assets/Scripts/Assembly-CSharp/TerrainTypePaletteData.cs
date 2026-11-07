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
		return default;
	}
}
