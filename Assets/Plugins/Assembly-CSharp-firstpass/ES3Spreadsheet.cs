using System.Collections.Generic;
using System;using System.IO;using System.Runtime.CompilerServices;using System.Text;using ES3Internal;
public class ES3Spreadsheet
{
	protected struct Index
	{
		public int col;

		public int row;

		public Index(int col, int row)
		{
			this.col = col;
			this.row = row;
		}
	}

	private int cols;

	private int rows;

	private Dictionary<Index, string> cells;

	private const string QUOTE = "\"";

	private const char QUOTE_CHAR = '"';

	private const char COMMA_CHAR = ',';

	private const char NEWLINE_CHAR = '\n';

	private const string ESCAPED_QUOTE = "\"\"";

	private static char[] CHARS_TO_ESCAPE;

	public int ColumnCount 	{
		get
		{
			return cols;
		}
	}

	public int RowCount 	{
		get
		{
			return rows;
		}
	}

	public void SetCell<T>(int col, int row, object value)
	{
	}

	private void SetCell(int col, int row, string value)
	{
	}

	public T GetCell<T>(int col, int row)
	{
		return default;
	}

	public void Load(string filePath)
	{
	}

	public void Load(string filePath, ES3Settings settings)
	{
	}

	public void Load(ES3Settings settings)
	{
	}

	public void Save(string filePath)
	{
	}

	public void Save(string filePath, ES3Settings settings)
	{
	}

	public void Save(ES3Settings settings)
	{
		Save(settings, append: false);
	}

	public void Save(string filePath, bool append)
	{
	}

	public void Save(string filePath, ES3Settings settings, bool append)
	{
	}

	public void Save(ES3Settings settings, bool append)
	{
	}

	private static string Escape(string str, bool isAlreadyWrappedInQuotes = false)
	{
		return null;
	}

	private static string Unescape(string str)
	{
		return null;
	}

	private string[,] ToArray()
	{
		return null;
	}
}
