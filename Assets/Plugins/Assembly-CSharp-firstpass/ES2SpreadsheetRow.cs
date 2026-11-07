using System.Collections.Generic;
using System;using System.Text;
public class ES2SpreadsheetRow
{
	private List<string> cells;

	public int cellCount 	=> 0;
	public string this[int col]
{		get
		{
			return GetCell(col);
		}
		set
		{
			SetCell(col, value);
		}
}
	public void SetCell(int col, string value)
	{
		SizeRowToFitColumn(col);
		((List<object>)(object)cells)[col] = value;
	}

	public string GetCell(int col)
	{
		return null;
	}

	public byte[] GetCellBytes(int col)
	{
		string cell = GetCell(col);
		return ((ES2SpreadsheetRow)(object)cell).GetBytes(cell);
	}

	private void SizeRowToFitColumn(int col)
	{
	}

	private byte[] GetBytes(string data)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
