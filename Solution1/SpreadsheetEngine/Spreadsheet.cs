// <copyright file="Spreadsheet.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

public class Spreadsheet
{
    public Spreadsheet(int rowCount, int columnCount)
    {
        var Cells = Cell[rowCount, columnCount];
    }
    
    
    public Cell GetCell(int rowIndex, int columnIndex)
    {
        return null;
    }

    public Cell GetCell(string cellName)
    {
        return null;
    }
}