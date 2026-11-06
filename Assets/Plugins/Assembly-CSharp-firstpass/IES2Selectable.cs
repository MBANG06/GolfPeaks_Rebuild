using UnityEngine;

public interface IES2Selectable
{
	bool selected { get; set; }

	bool selectionChanged { get; set; }

	bool buttonSelected { get; set; }

	bool buttonSelectionChanged { get; set; }

	Object undoRecordObject { get; }
}
