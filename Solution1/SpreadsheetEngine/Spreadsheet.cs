// <copyright file="Spreadsheet.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Xml.Linq;

/// <summary>
/// Spreadsheet that holds 2d array of cells.
/// </summary>
public class Spreadsheet : INotifyPropertyChanged
{
    /// <summary>
    /// Num of columns.
    /// </summary>
    private int columnCount;

    /// <summary>
    /// Num of rows.
    /// </summary>
    private int rowCount;

    /// <summary>
    /// 2d array of cells.
    /// </summary>
    private Cell[,] cells;

    private bool isLoading = false;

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
    /// Gets command manager for the spreadsheet, which manages the execution and undo/redo of commands that modify the spreadsheet's state.
    /// </summary>
    public CommandManager CommandManager { get; } = new CommandManager();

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

    /// <summary>
    /// Changes the text of the cell at the specified row and column indexes to the new text provided,
    /// using a command pattern to allow for undo/redo functionality.
    /// </summary>
    /// <param name="rowIndex">Index of the row that the cell is located at.</param>
    /// <param name="columnIndex">Index of the column that the cell is located at.</param>
    /// <param name="newText">The new text to set for the cell.</param>
    public void ChangeCellText(int rowIndex, int columnIndex, string newText)
    {
        Cell cell = this.GetCell(rowIndex, columnIndex);
        if (cell != null)
        {
            var command = new ChangeCellTextCommand(cell, newText);
            this.CommandManager.Execute(command);
        }
    }

    /// <summary>
    /// Changes the background color of the specified cells to the new color provided, using a command pattern
    /// to allow for undo/redo functionality.
    /// </summary>
    /// <param name="cells">A collection of tuples representing the row and column indexes of the cells to change.</param>
    /// <param name="newColor">The new background color to set for the specified cells.</param>
    public void ChangeCellBGColor(IEnumerable<(int Row, int Col)> cells, uint newColor)
    {
        var commands = cells.Select(cell => new ChangeCellColorCommand(this.GetCell(cell.Row, cell.Col), newColor));
        var compositeCommand = new CompositeCommand(commands);
        this.CommandManager.Execute(compositeCommand);
    }

    /// <summary>
    /// Saves the current state of the spreadsheet to the provided stream in XML format, including only cells that have non-default text or background color values.
    /// </summary>
    /// <param name="stream">The stream to which the XML data will be written.</param>
    public void Save(Stream stream)
    {
        var xml = new XDocument(new XElement("Spreadsheet"));
        foreach (var cell in this.cells)
        {
            bool isDefaultText = cell.Text == string.Empty || cell.Text == null;
            bool isDefaultColor = cell.BGColor == 0xFFFFFFFF;
            if (isDefaultText && isDefaultColor)
            {
                continue;
            }

            var cellElement = new XElement(
                "Cell",
                new XAttribute("Name", cell.Name));
            if (!isDefaultText)
            {
                cellElement.Add(new XElement("Text", cell.Text));
            }

            if (!isDefaultColor)
            {
                cellElement.Add(new XElement("BGColor", cell.BGColor.ToString("X")));
            }

            xml.Root.Add(cellElement);
        }

        xml.Save(stream);
    }

    /// <summary>
    /// Clears the spreadsheet by resetting the text and background color of all cells to their default values (empty text and white background).
    /// </summary>
    public void Clear()
    {
        for (int i = 0; i < this.RowCount; i++)
        {
            for (int j = 0; j < this.ColumnCount; j++)
            {
                var cell = this.GetCell(i, j);
                if (cell != null)
                {
                    cell.Text = string.Empty;
                    cell.BGColor = 0xFFFFFFFF;
                }
            }
        }
    }

    /// <summary>
    /// Loads the spreadsheet data from the provided stream, which is expected to contain XML data representing the state of the spreadsheet.
    /// </summary>
    /// <param name="stream">The stream containing the XML data to load.</param>
    public void Load(Stream stream)
    {
        this.isLoading = true;
        this.RemoveReferences();
        this.Clear();
        this.SubscribeToCells();
        this.isLoading = false;
        var xml = XDocument.Load(stream);
        foreach (var cellElement in xml.Root.Elements())
        {
            if (cellElement.Name.LocalName.ToLower() != "cell")
            {
                continue;
            }

            var cellNameAttribute = cellElement.Attributes().FirstOrDefault(a => a.Name.LocalName.Equals("name", StringComparison.OrdinalIgnoreCase));
            foreach (var child in cellElement.Elements())
            {
                string tag = child.Name.LocalName;
                if (tag.ToLower() == "text")
                {
                    this.GetCell(cellNameAttribute.Value).Text = child.Value;
                }
                else if (tag.ToLower() == "bgcolor")
                {
                    var color = child.Value;
                    if (color.Length == 6)
                    {
                        color = "FF" + color;
                    }

                    this.GetCell(cellNameAttribute.Value).BGColor = Convert.ToUInt32(color, 16);
                }
            }
        }

        this.CommandManager.Clear();
    }

    /// <summary>
    /// Removes all property change event subscriptions from the cells in the spreadsheet, effectively disconnecting any listeners that
    /// were previously subscribed to cell property changes. This is typically used before clearing or reloading the spreadsheet to
    /// prevent unintended side effects from event handlers being triggered during the update process.
    /// </summary>
    private void RemoveReferences()
    {
        for (int i = 0; i < this.RowCount; i++)
        {
            for (int j = 0; j < this.ColumnCount; j++)
            {
                var cell = this.GetCell(i, j);
                if (cell != null)
                {
                    cell.ClearSubscribers();
                }
            }
        }
    }

    /// <summary>
    /// Resubscribes the CellChangeHandler to the PropertyChanged event of each cell in the spreadsheet.
    /// This is necessary after clearing or reloading the spreadsheet.
    /// </summary>
    private void SubscribeToCells()
    {
        for (int i = 0; i < this.RowCount; i++)
        {
            for (int j = 0; j < this.ColumnCount; j++)
            {
                var cell = this.GetCell(i, j);
                if (cell != null)
                {
                    cell.PropertyChanged += this.CellChangeHandler;
                }
            }
        }
    }

    /// <summary>
    /// Handles changes to a cell's properties and updates cell expressions and dependencies as needed.
    /// </summary>
    /// <remarks>This handler updates cell values and manages dependencies when a cell's text is modified,
    /// particularly when the text represents an expression. It also propagates the PropertyChanged event to notify
    /// listeners of changes.</remarks>
    /// <param name="sender">The source of the event, expected to be a Cell instance whose property has changed.</param>
    /// <param name="e">An object that contains the event data, specifying which property has changed.</param>
    private void CellChangeHandler(object? sender, PropertyChangedEventArgs e)
    {
        if (this.isLoading)
        {
            return;
        }

        if (sender is Cell)
        {
            if (e.PropertyName == "BGColor")
            {
            }
            else
            {
                var c = (Cell)sender;
                if (c.Text.Length > 1 && c.Text[0] == '=')
                {
                    List<string> referencedVars = c.InitializeExpression(c.Text.Substring(1));
                    foreach (string s in referencedVars)
                    {
                        if (s.Length >= 2 && s[0] >= 'A' && s[0] <= 'Z')
                        {
                            Cell referencedCell = this.GetCell(s);
                            if (referencedCell != null)
                            {
                                c.AddVariable(s, referencedCell.Evaluate());
                                referencedCell.PropertyChanged += c.UpdateReference;
                            }
                        }
                    }

                    try
                    {
                        c.Value = c.Evaluate().ToString();
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    c.InitializeExpression(c.Text);
                    c.Value = c.Evaluate().ToString();
                }
            }
        }

        this.PropertyChanged?.Invoke(sender, e);
    }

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
}