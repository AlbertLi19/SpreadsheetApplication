// <copyright file="Spreadsheet.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SpreadsheetEngine;

public class Spreadsheet : INotifyPropertyChanged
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
        this.rowCount = rowCount;
        this.columnCount = columnCount;
        Cells = new Cell[rowCount, columnCount];
        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < columnCount; j++)
            {
                var newCell = new SpreadsheetCell(i, j);
                newCell.Text = "";
                newCell.Value = "";
                Cells[i, j] = newCell;
                newCell.PropertyChanged += this.CellChangeHandler;
            }
        }

    }
    
    public Cell GetCell(int rowIndex, int columnIndex)
    {
        if (rowIndex < 0 || rowIndex >= RowCount || columnIndex < 0 || columnIndex >= ColumnCount)
        {
            return null;
        }
        Cell cell = Cells[rowIndex, columnIndex];
        return cell;
    }

    public Cell GetCell(string cellName)
    {
        if (cellName.Length <= 1)
        {
            return null;
        }
        int columnIndex = cellName[0] - 'A';
        int rowIndex = int.Parse(cellName.Substring(1)) - 1;
        return GetCell(rowIndex, columnIndex);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void CellChangeHandler(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is Cell c)
        {
            if (c.Text != null && c.Text.Length > 1 && c.Text[0] == '=')
            {
                Cell tempCell = this.GetCell(c.Text.Substring(1));
                if (tempCell != null)
                {
                    c.Value = tempCell.Value;
                }
                else
                {
                    c.Value = c.Text;
                }
            }
            else
            {
                c.Value = c.Text;
            }
        }
        this.PropertyChanged?.Invoke(this, e);
    }

}