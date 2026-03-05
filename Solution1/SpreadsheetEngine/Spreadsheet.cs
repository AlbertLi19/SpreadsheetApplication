// <copyright file="Spreadsheet.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.ComponentModel;
using System.Runtime.CompilerServices;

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
                newCell.PropertyChanged += this.CellPropertyChanged;
            }
        }

    }
    
    //TODO
    public Cell GetCell(int rowIndex, int columnIndex)
    {
        if (rowIndex < 0 || rowIndex >= RowCount || columnIndex < 0 || columnIndex >= ColumnCount)
        {
            return null;
        }
        Cell cell = Cells[rowIndex, columnIndex];
        return cell;
    }

    
    public event PropertyChangedEventHandler? CellPropertyChanged;


    protected virtual void OnCellPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.CellPropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }


}