// <copyright file="Spreadsheet.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

public class Spreadsheet
{
    private Cell[,] cells;

    private int columnCount;
    
    private int rowCount;

    public int ColumnCount => columnCount;

    public int RowCount => rowCount;

    public Cell[,] Cells
    {
        get { return cells; }
        set { cells = value; }
    }

    public Spreadsheet(int rowCount, int columnCount)
    {
        Cells = new Cell[rowCount, columnCount];
        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < columnCount; j++)
            {
                var newCell = new SpreadsheetCell(i, j);
                Cells[i, j] = newCell;
            }
        }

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