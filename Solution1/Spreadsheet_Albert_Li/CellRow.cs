// <copyright file="CellRow.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Spreadsheet_Albert_Li;

using SpreadsheetEngine;

/// <summary>
/// Array of cells representing a row of cells.
/// </summary>
public class CellRow
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CellRow"/> class.
    /// </summary>
    /// <param name="cells">Row of cells as array.</param>
    public CellRow(Cell[] cells)
    {
        this.Cells = cells;
    }

    /// <summary>
    /// Gets or sets a row of cells as an array.
    /// </summary>
    public Cell[] Cells { get; set; }

}