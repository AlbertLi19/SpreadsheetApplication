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
    /// Represents the underlying expression tree used for evaluating or manipulating expressions within the containing
    /// class.
    /// </summary>
    /// <remarks>This field is intended for internal use and should not be accessed directly by consumers of
    /// the class. Modifying the expression tree may affect the behavior of expression evaluation or transformation
    /// methods.</remarks>
    private ExpressionTree expressionTree;

    /// <summary>
    /// The calculated expression from Text.
    /// </summary>
    private string value;

    /// <summary>
    /// Plain text of the cell, without calculations.
    /// </summary>
    private string text;

    /// <summary>
    /// Color of the cell, represented as a 32-bit unsigned integer in ARGB format (Alpha, Red, Green, Blue).
    /// </summary>
    private uint bgColor = 0xFFFFFFFF;

    /// <summary>
    /// Boolean flag indicating whether the cell is currently in the process of loading data. This flag can be used to prevent
    /// unnecessary updates or events from being triggered during the loading process.
    /// </summary>
    private bool isLoading = false;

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
    /// Gets or sets the background color of the cell. The color is represented as a 32-bit unsigned integer in ARGB format (Alpha, Red, Green, Blue).
    /// </summary>
    public uint BGColor
    {
        get => this.bgColor;
        set
        {
            if (this.bgColor != value)
            {
                this.bgColor = value;
                this.PropertyChanged(this, new PropertyChangedEventArgs("BGColor"));
            }
        }
    }

    /// <summary>
    /// Gets the name of the cell in standard spreadsheet notation (for example, "A1").
    /// </summary>
    /// <remarks>The cell name is constructed using the column letter followed by the row number, both
    /// starting from 1. For example, the cell at column index 0 and row index 0 is named "A1".</remarks>
    public string Name
    {
        get
        {
            StringBuilder sb = new StringBuilder();
            sb.Append((char)('A' + this.ColumnIndex));
            sb.Append((this.RowIndex + 1).ToString());
            return sb.ToString();
        }
    }

    /// <summary>
    /// Gets or sets plain text version of cell, only changing if the new text is different.
    /// </summary>
    public string Text
    {
        get => this.text;

        set
        {
            if (this.text != value)
            {
                this.text = value;
                this.PropertyChanged(this, new PropertyChangedEventArgs("Text"));
            }
        }
    }

    /// <summary>
    /// Gets calculated value of the cell.
    /// </summary>
    public string Value
    {
        get
        {
            return this.value;
        }

        internal set
        {
            this.value = value;
            this.PropertyChanged(this, new PropertyChangedEventArgs("Value"));
        }
    }

    /// <summary>
    /// Evaluates the current expression and returns its calculated value.
    /// </summary>
    /// <remarks>If the expression is not set or an error occurs during evaluation, this method returns 0
    /// instead of throwing an exception. This allows callers to handle invalid or missing expressions gracefully
    /// without additional error handling.</remarks>
    /// <returns>The result of evaluating the expression as a double. Returns 0 if the expression is invalid or an error occurs
    /// during evaluation.</returns>
    public double? Evaluate()
    {
        try
        {
            if (this.expressionTree == null)
            {
                return null;
            }

            return this.expressionTree.Evaluate();
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Resets all properties of the object to their default values.
    /// </summary>
    /// <remarks>Use this method to clear the current state and restore the object to its initial
    /// configuration. After calling this method, all user-entered or computed values will be removed.</remarks>
    public void Reset()
    {
        this.text = string.Empty;
        this.value = string.Empty;
        this.bgColor = 0xFFFFFFFF;
        this.expressionTree = null;
    }

    /// <summary>
    /// Initializes the expression tree with the specified expression and returns the names of all variables used in the
    /// expression.
    /// </summary>
    /// <param name="expression">The expression to initialize the expression tree with. Cannot be null.</param>
    /// <returns>A list of strings containing the names of all variables found in the expression. The list will be empty if the
    /// expression contains no variables.</returns>
    public List<string> InitializeExpression(string expression)
    {
        if (this.expressionTree == null)
        {
            this.expressionTree = new ExpressionTree(expression);
        }
        else
        {
            this.expressionTree.Initialize(expression);
        }

        return this.expressionTree.GetVariableNames();
    }

    /// <summary>
    /// Adds or updates a variable with the specified name and value in the expression tree.
    /// </summary>
    /// <param name="varName">The name of the variable to add or update. Cannot be null or empty.</param>
    /// <param name="value">The value to assign to the variable.</param>
    public void AddVariable(string varName, double? value)
    {
        this.expressionTree.SetVariable(varName, value);
    }

    /// <summary>
    /// Handles property change notifications for referenced cells and updates the current cell's value if the
    /// referenced cell's value changes.
    /// </summary>
    /// <remarks>This method is typically used in spreadsheet-like scenarios where a cell's value depends on
    /// other cells. It ensures that changes in referenced cells are reflected in the current cell's value. If the
    /// referenced cell's value cannot be parsed as a number, the variable is set to zero.</remarks>
    /// <param name="sender">The cell object that triggered the property change event. Expected to be of type Cell.</param>
    /// <param name="e">The event data containing information about the property that changed. Only updates are performed when the
    /// property name is "Value".</param>
    public void UpdateReference(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != "Value")
        {
            return;
        }

        if (this.expressionTree == null)
        {
            return;
        }

        Cell refCell = (Cell)sender;
        double.TryParse(refCell.Value, out double value);

        this.expressionTree.SetVariable(refCell.Name, value);
        if (this.Value == this.Evaluate()?.ToString())
        {
            return;
        }

        string newVal = this.Evaluate()?.ToString() ?? "!(error)";
        if (this.Value != newVal)
        {
            this.Value = newVal;
        }
    }

    /// <summary>
    /// Determines whether the current expression tree is empty.
    /// </summary>
    /// <returns>true if the expression tree is null or evaluates to null; otherwise, false.</returns>
    public bool IsEmpty()
    {
        return this.expressionTree == null || this.expressionTree.Evaluate() == null;
    }

    /// <summary>
    /// Clears all variables from the expression tree, effectively resetting any variable assignments and allowing for a fresh evaluation of
    /// the expression without any previously set variable values. This method is useful for scenarios where the expression needs to be
    /// re-evaluated with new variable values or when resetting the state of the expression tree is necessary.
    /// </summary>
    public void ClearVariables()
    {
        if (this.expressionTree != null)
        {
            this.expressionTree.Clear();
        }
    }
}