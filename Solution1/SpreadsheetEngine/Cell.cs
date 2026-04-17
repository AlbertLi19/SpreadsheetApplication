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
            if (value == string.Empty)
            {
                this.text = string.Empty;
                this.value = string.Empty;
                this.expressionTree = null;
                this.PropertyChanged(this, new PropertyChangedEventArgs("Value"));
            }

            if (this.text == value)
            {
            }
            else
            {
                this.text = value;
                if (this.text.StartsWith("="))
                {
                    this.InitializeExpression(this.text.Substring(1));
                    this.Value = this.Evaluate().ToString();

                    // Evaluate expression.
                }
                else
                {
                    this.expressionTree = null;
                    this.Value = value;
                }

                this.PropertyChanged(this, new PropertyChangedEventArgs("Value"));
            }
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
    /// Clears all subscribers from the PropertyChanged event, effectively resetting the event to an empty state.
    /// This can be useful in scenarios where you want to remove all event handlers or subscribers that are currently attached
    /// to the PropertyChanged event, such as when resetting the state of the cell or preparing it for reuse without any existing listeners.
    /// </summary>
    public void ClearSubscribers()
    {
        this.PropertyChanged = (sender, e) => { };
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
    /// Handles changes to a referenced cell and updates the current cell's value accordingly.
    /// </summary>
    /// <remarks>This method is typically used as an event handler for cell value changes in a
    /// spreadsheet-like environment. It updates the internal expression tree and notifies listeners that the value has
    /// changed.</remarks>
    /// <param name="sender">The cell that triggered the event. Must be of type Cell.</param>
    /// <param name="e">The event data associated with the property change.</param>
    public void UpdateReference(object sender, EventArgs e)
    {
        if (this.expressionTree != null)
        {
            this.expressionTree.SetVariable(((Cell)sender).Name, ((Cell)sender).Evaluate());
        }

        this.Value = this.Evaluate().ToString();
        this.PropertyChanged(this, new PropertyChangedEventArgs("Value"));
    }
}