using System;

[Flags]
public enum ShakeAxes
{
	None = 0,
	X = 1,
	Y = 2,
	XY = X | Y,
	Z = 4,
	XZ = X | Z,
	YZ = Y | Z,
	XYZ = XY | Z
}
