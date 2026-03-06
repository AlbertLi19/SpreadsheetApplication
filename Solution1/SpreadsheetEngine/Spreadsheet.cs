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
                newCell.Text = i.ToString() + ", " + j.ToString();
                Cells[i, j] = newCell;
                newCell.PropertyChanged += this.PropertyChanged;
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
        int rowIndex = cellName[0] - 'A';
        int columnIndex = int.Parse(cellName.Substring(1));
        return GetCell(rowIndex, columnIndex);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}