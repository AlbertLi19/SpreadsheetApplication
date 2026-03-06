// <copyright file="Cell.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

using System.ComponentModel;
using System.Text;

/// <summary>
/// Represents one cell in the spreadsheet.
/// </summary>
public abstract class Cell : INotifyPropertyChanged
{
    /// <summary>
    /// The calculated expression from Text.
    /// </summary>
    private string value;

    /// <summary>
    /// Plain text of the cell, without calculations.
    /// </summary>
    private string text;

    /// <summary>
    /// Initializes a new instance of the <see cref="Cell"/> class.
    /// </summary>
    /// <param name="rowIndex">Index of row.</param>
    /// <param name="columnIndex">Index of column.</param>
    protected Cell(int rowIndex, int columnIndex)
    {
        this.RowIndex = rowIndex;
        this.ColumnIndex = columnIndex;
    }

    /// <summary>
    /// Event handler for when cell changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged = (sender, e) => { };

    /// <summary>
    /// Gets row index of the cell.
    /// </summary>
    public int RowIndex { get; }

    /// <summary>
    /// Gets column index of the cell.
    /// </summary>
    public int ColumnIndex { get; }

    /// <summary>
    /// Gets or sets plain text version of cell, only changing if the new text is different.
    /// </summary>
    public string Text
    {
        get => this.text;

        set
        {
            if (this.text == value)
            {
                return;
            }

            this.text = value;
            this.PropertyChanged(this, new PropertyChangedEventArgs("Value"));
        }
    }

    /// <summary>
    /// Gets calculated value of the cell.
    /// </summary>
    public string Value
    {
        get { return this.value; }
        internal set { this.value = value; }
    }
}