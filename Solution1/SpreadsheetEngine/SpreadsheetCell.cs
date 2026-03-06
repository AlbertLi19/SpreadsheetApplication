// <copyright file="SpreadsheetCell.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// Cell for spreadsheet, inherits Cell.
/// </summary>
public class SpreadsheetCell : Cell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SpreadsheetCell"/> class.
    /// </summary>
    /// <param name="rowIndex">Index of the row in the spreadsheet for the cell.</param>
    /// <param name="columnIndex">Index of the column in the spreadsheet for the cell.</param>
    public SpreadsheetCell(int rowIndex, int columnIndex)
        : base(rowIndex, columnIndex)
    {
    }
}