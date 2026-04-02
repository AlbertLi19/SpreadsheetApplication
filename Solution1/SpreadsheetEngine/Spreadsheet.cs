// <copyright file="Spreadsheet.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

using System.ComponentModel;
using System.Runtime.CompilerServices;

/// <summary>
/// Spreadsheet that holds 2d array of cells.
/// </summary>
public class Spreadsheet : INotifyPropertyChanged
{
    /// <summary>
    /// Cell for spreadsheet, inherits Cell.
    /// </summary>
    private class SpreadsheetCell : Cell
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
    
    private Cell[,] cells;

    private int columnCount;

    private int rowCount;

    /// <summary>
    /// Initializes a new instance of the <see cref="Spreadsheet"/> class.
    /// </summary>
    /// <param name="rowCount">Number of rows.</param>
    /// <param name="columnCount">Number of columns.</param>
    public Spreadsheet(int rowCount, int columnCount)
    {
        this.rowCount = rowCount;
        this.columnCount = columnCount;
        this.Cells = new Cell[rowCount, columnCount];
        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < columnCount; j++)
            {
                var newCell = new SpreadsheetCell(i, j);
                newCell.Text = string.Empty;
                newCell.Value = string.Empty;
                this.Cells[i, j] = newCell;
                newCell.PropertyChanged += this.CellChangeHandler;
            }
        }
    }

    /// <summary>
    /// Event handler for spreadsheet.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets the number of columns.
    /// </summary>
    public int ColumnCount => this.columnCount;

    /// <summary>
    /// Gets the number of rows.
    /// </summary>
    public int RowCount => this.rowCount;

    /// <summary>
    /// Gets or sets the 2d array of cells.
    /// </summary>
    public Cell[,] Cells
    {
        get { return this.cells; }
        set { this.cells = value; }
    }

    /// <summary>
    /// Gets the cell at the given row and column indexes.
    /// </summary>
    /// <param name="rowIndex">Index of the row that the cell is located at.</param>
    /// <param name="columnIndex">Index of the column that the cell is located at.</param>
    /// <returns>The cell at the specified location or null if not found.</returns>
    public Cell GetCell(int rowIndex, int columnIndex)
    {
        if (rowIndex < 0 || rowIndex >= this.RowCount || columnIndex < 0 || columnIndex >= this.ColumnCount)
        {
            return null;
        }

        Cell cell = this.Cells[rowIndex, columnIndex];
        return cell;
    }

    /// <summary>
    /// Gets the cell with the matching name.
    /// </summary>
    /// <param name="cellName">Name of the cell to find, using capital letter for column, then number for row.</param>
    /// <returns>Cell with the matching name, or null if not found.</returns>
    public Cell GetCell(string cellName)
    {
        if (cellName.Length <= 1)
        {
            return null;
        }

        int columnIndex = cellName[0] - 'A';
        int rowIndex = int.Parse(cellName.Substring(1)) - 1;
        return this.GetCell(rowIndex, columnIndex);
    }

    private void CellChangeHandler(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is Cell c)
        {
            if (c.Text.Length > 1 && c.Text[0] == '=')
            {
                ExpressionTree tree = new ExpressionTree(c.Text.Substring(1));
                List<string> variableNames = tree.GetVariableNames();
                foreach (string s in variableNames)
                {
                    if (s.Length < 2 || s[0] < 'A' || s[0] > 'Z')
                    {
                        throw new Exception("Invalid variable name in expression.");
                    }
                    else
                    {
                        int column = s[0] - 'A';
                        int row = int.Parse(s.Substring(1)) - 1; // start at 1 or not?
                        if (row < 0 || row >= this.RowCount || column < 0 || column >= this.ColumnCount)
                        {
                            throw new Exception("Variable name in expression is out of bounds.");
                        }
                        else
                        {
                            Cell foundCell = this.GetCell(row, column);
                            if (foundCell == null)
                            {
                                throw new Exception("Variable name in expression does not correspond to a cell.");
                            }
                            else
                            {
                                if (double.TryParse(foundCell.Value, out double variableValue))
                                {
                                    tree.SetVariable(s, variableValue);
                                }
                                else
                                {
                                    throw new Exception("Variable value in expression is not a number.");
                                }
                            }
                        }
                    }
                }
                c.Value = tree.Evaluate().ToString();
            }
            else
            {
                c.Value = c.Text;
            }
        }

        this.PropertyChanged?.Invoke(sender, e);
    }
}