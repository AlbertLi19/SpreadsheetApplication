// <copyright file="Spreadsheet.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

using System.ComponentModel;
using System.Linq.Expressions;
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

    /// <summary>
    /// Is loading flag, used to prevent events from being triggered during loading process.
    /// </summary>
    private bool isLoading = false;

    /// <summary>
    /// Represents the dependencies between cells in the spreadsheet, where the key is a cell name and the value is a set
    /// of cell names that the key cell references in its expression. This structure allows for efficient tracking of which cells
    /// depend on which other cells, enabling proper updates and recalculations when cell values change. The dictionary uses
    /// case-insensitive string comparison to ensure that cell references are treated as case-insensitive.
    /// </summary>
    private Dictionary<string, HashSet<string>> references = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Represents a mapping from a key to a set of dependent values, using case-insensitive string comparison for keys.
    /// </summary>
    /// <remarks>This dictionary can be used to track dependencies where each key may have multiple associated
    /// dependents. Key lookups are performed in a case-insensitive manner using ordinal rules.</remarks>
    private Dictionary<string, HashSet<string>> dependents = new(StringComparer.OrdinalIgnoreCase);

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

        try
        {
            int columnIndex = cellName[0] - 'A';
            int rowIndex = int.Parse(cellName.Substring(1)) - 1;
            return this.GetCell(rowIndex, columnIndex);
        }
        catch (Exception ex)
        {
            return null;
        }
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
                    cell.Reset();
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

        foreach (var reference in this.references)
        {
            string cellName = reference.Key;
            foreach (string referencedCell in reference.Value)
            {
                var cell = this.GetCell(cellName);
                var refCell = this.GetCell(referencedCell);
                if (cell != null && refCell != null)
                {
                    refCell.PropertyChanged -= cell.UpdateReference;
                }
            }
        }

        this.references.Clear();
        this.dependents.Clear();
        this.Clear();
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

        this.isLoading = false;
        this.CommandManager.Clear();
        for (int i = 0; i < this.RowCount; i++)
        {
            foreach (var cell in this.cells)
            {
                if (!string.IsNullOrEmpty(cell.Text))
                {
                    this.CellChangeHelper(cell);
                }
            }

            foreach (var cell in this.cells)
            {
                this.RecalculateDependents(cell.Name);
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
                Cell cell = (Cell)sender;
                this.PropertyChanged?.Invoke(cell, new PropertyChangedEventArgs("BGColor"));
            }
            else if (e.PropertyName == "Text")
            {
                Cell cell = (Cell)sender;
                this.CellChangeHelper(cell);
            }
            else if (e.PropertyName == "Value")
            {
                Cell cell = (Cell)sender;
                this.PropertyChanged?.Invoke(cell, new PropertyChangedEventArgs(cell.Name));
            }
        }
    }

    /// <summary>
    /// Checks for circular references in cell dependencies by performing a depth-first search through the dependency graph.
    /// Checks if the target cell is reachable from the starting cell, which would indicate a circular reference. The method
    /// uses a set of visited cells to avoid infinite loops during the traversal.
    /// </summary>
    /// <param name="start">The starting cell name for the circular reference check.</param>
    /// <param name="target">The target cell name to check for a circular reference.</param>
    /// <param name="visited">A set of visited cell names to track the traversal and prevent infinite loops.</param>
    /// <returns>True if a circular reference is detected; otherwise, false.</returns>
    private bool HasCircularReference(string start, string target, HashSet<string> visited = null)
    {
        visited ??= new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!visited.Add(target))
        {
            return false;
        }

        if (!this.references.ContainsKey(target))
        {
            return false;
        }

        foreach (var next in this.references[target])
        {
            if (string.Equals(next, start, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (this.HasCircularReference(start, next, visited))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Removes all dependency relationships for the specified cell, detaching it from any cells it references and
    /// updating dependent tracking accordingly.
    /// </summary>
    /// <remarks>This method should be called when a cell is being deleted or its formula is being cleared to
    /// ensure that dependency tracking remains accurate. After calling this method, the specified cell will no longer
    /// be considered a dependent or reference of any other cell.</remarks>
    /// <param name="cellName">The name of the cell whose dependencies are to be removed. Cannot be null.</param>
    private void RemoveDependencies(string cellName)
    {
        if (this.references.TryGetValue(cellName, out var referencedCells))
        {
            foreach (string referencedCell in referencedCells)
            {
                if (this.GetCell(referencedCell) is Cell cell)
                {
                    cell.PropertyChanged -= this.GetCell(cellName).UpdateReference;
                }

                if (this.dependents.TryGetValue(referencedCell, out var dependentsSet))
                {
                    dependentsSet.Remove(cellName);
                    if (dependentsSet.Count == 0)
                    {
                        this.dependents.Remove(referencedCell);
                    }
                }
            }

            this.references.Remove(cellName);
        }
    }

    /// <summary>
    /// Adds dependencies between the specified cell and the collection of referenced cells, updating both reference and
    /// dependent relationships.
    /// </summary>
    /// <remarks>If a referenced cell or the specified cell does not exist, no event subscription is created
    /// for that cell. This method updates both the references and dependents collections to maintain bidirectional
    /// dependency tracking.</remarks>
    /// <param name="cellName">The name of the cell for which dependencies are being added. Cannot be null or empty.</param>
    /// <param name="referencedCells">A collection of cell names that the specified cell depends on. Each referenced cell will be tracked as a
    /// dependency.</param>
    private void AddDependencies(string cellName, IEnumerable<string> referencedCells)
    {
        if (!this.references.ContainsKey(cellName))
        {
            this.references[cellName] = new HashSet<string>();
        }

        foreach (string referencedCell in referencedCells)
        {
            this.references[cellName].Add(referencedCell);

            if (!this.dependents.ContainsKey(referencedCell))
            {
                this.dependents[referencedCell] = new HashSet<string>();
            }

            this.dependents[referencedCell].Add(cellName);
            Cell refCell = this.GetCell(referencedCell);
            Cell thisCell = this.GetCell(cellName);

            if (refCell != null && thisCell != null)
            {
                refCell.PropertyChanged += thisCell.UpdateReference;
            }
        }
    }

    /// <summary>
    /// Recalculates all cells that are transitively dependent on the specified cell.
    /// </summary>
    /// <remarks>This method updates all dependent cells in dependency order, ensuring that any changes to the
    /// specified cell are reflected in its dependents. If the cell has no dependents, the method performs no
    /// action.</remarks>
    /// <param name="cellName">The name of the cell whose dependents should be recalculated. The comparison is case-insensitive.</param>
    private void RecalculateDependents(string cellName)
    {
        if (!this.dependents.TryGetValue(cellName, out var firstlevel))
        {
            return;
        }

        Queue<string> toRecalculate = new Queue<string>(firstlevel);
        HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (toRecalculate.Count > 0)
        {
            string current = toRecalculate.Dequeue();
            if (!visited.Add(current))
            {
                continue;
            }

            if (this.GetCell(current) is Cell cell)
            {
                this.RecalculateCell(cell);
            }

            if (this.dependents.TryGetValue(current, out var nextLevel))
            {
                foreach (string dependent in nextLevel)
                {
                    if (!visited.Contains(dependent))
                    {
                        toRecalculate.Enqueue(dependent);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Processes changes to the specified cell, updating its value and managing dependencies based on the cell's
    /// content.
    /// </summary>
    /// <remarks>If the cell contains a formula (text starting with '='), the method validates references,
    /// checks for self and circular references, and updates dependencies accordingly. If invalid references are
    /// detected, the cell's value is set to an error message. This method also triggers recalculation of dependent
    /// cells as necessary.</remarks>
    /// <param name="cell">The cell to process. The cell's text and value are evaluated and updated, and dependencies are recalculated as
    /// needed.</param>
    private void CellChangeHelper(Cell cell)
    {
        string text = cell.Text ?? string.Empty;

        this.RemoveDependencies(cell.Name);

        if (text == string.Empty)
        {
            cell.Value = string.Empty;
            this.RecalculateDependents(cell.Name);
            return;
        }

        if (!text.StartsWith("="))
        {
            cell.Value = text;
            this.RecalculateDependents(cell.Name);
            return;
        }

        string expression = text.Substring(1);
        List<string> refs = cell.InitializeExpression(expression);
        refs = refs.Select(r => r.ToUpper()).ToList();
        cell.ClearVariables();

        foreach (string reference in refs)
        {
            if (!this.IsValidName(reference))
            {
                cell.Value = "!(bad reference)";
                this.RecalculateDependents(cell.Name);
                return;
            }
        }

        if (refs.Contains(cell.Name))
        {
            cell.Value = "!(self reference)";
            this.RecalculateDependents(cell.Name);
            return;
        }

        foreach (string reference in refs)
        {
            if (this.HasCircularReference(cell.Name, reference))
            {
                cell.Value = "!(circular reference)";
                this.RecalculateDependents(cell.Name);
                return;
            }
        }

        this.AddDependencies(cell.Name, refs);
        foreach (string reference in refs)
        {
            Cell? refCell = this.GetCell(reference);
            double num = 0;
            if (refCell != null)
            {
                double? value = refCell?.Evaluate();
                num = value ?? 0;
            }

            cell.AddVariable(reference, num);
        }

        this.RecalculateCell(cell);
        this.RecalculateDependents(cell.Name);
    }

    /// <summary>
    /// Recalculates the value of the specified cell based on its current content.
    /// </summary>
    /// <remarks>If the cell is empty, its value is set to its text content. Otherwise, the cell's value is
    /// updated by evaluating its formula or expression. If evaluation fails, the value is set to a default error
    /// indicator.</remarks>
    /// <param name="cell">The cell to recalculate. Cannot be null.</param>
    private void RecalculateCell(Cell cell)
    {
        if (cell.IsEmpty())
        {
            cell.Value = cell.Text;
            return;
        }

        cell.Value = cell.Evaluate()?.ToString() ?? "!(error)";
    }

    /// <summary>
    /// Determines whether the specified name is a valid cell name according to the expected format.
    /// </summary>
    /// <param name="name">The cell name to validate. The name must begin with a letter followed by a positive integer within the valid row
    /// range.</param>
    /// <returns>true if the name is valid and within the allowed row range; otherwise, false.</returns>
    private bool IsValidName(string name)
    {
        return name != null && name.Length > 1
            && char.IsLetter(name[0])
            && int.TryParse(name.Substring(1), out int rowIndex)
            && rowIndex > 0
            && rowIndex <= this.RowCount;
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