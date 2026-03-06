// <copyright file="CellRow.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using SpreadsheetEngine;

namespace Spreadsheet_Albert_Li;

public class CellRow
{
    public Cell[] Cells { get; set; }

    public CellRow(Cell[] cells)
    {
        Cells = cells;
    }
}