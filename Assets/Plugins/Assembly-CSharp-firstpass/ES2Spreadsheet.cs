using System.Collections.Generic;

public class ES2Spreadsheet
{
	private List<ES2SpreadsheetRow> sheet;

	public bool append;

	private static byte[] comma;

	private static byte[] newline;

	public string this[int col, int row]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public void SetCell(int col, int row, object value)
	{
	}

	public string GetCell(int col, int row)
	{
		return null;
	}

	private void SizeSpreadsheetToFitRow(int row)
	{
	}

	public void Save(string path)
	{
	}

	public void Save(string path, ES2Settings settings)
	{
	}

	private static void GetCharacterConstants()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
