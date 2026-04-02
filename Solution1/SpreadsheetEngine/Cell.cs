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

    public ExpressionTree expressionTree;

    /// <summary>
    /// Initializes a new instance of the <see cref="Cell"/> class.
    /// </summary>
    /// <param name="rowIndex">Index of row.</param>
    /// <param name="columnIndex">Index of column.</param>
    protected Cell(int rowIndex, int columnIndex)
    {
        this.RowIndex = rowIndex;
        this.ColumnIndex = columnIndex;
        //expressionTree = new ExpressionTree(string.Empty);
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
            if (this.text == value)
            {

            }
            else
            {
                this.text = value;
                if (text.StartsWith("="))
                {
                    this.InitializeExpression(this.text.Substring(1));
                    this.Value = this.Evaluate().ToString();
                }
                else
                {
                    this.expressionTree = null;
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

    public double Evaluate()
    {
        try
        {

            if (expressionTree == null)
            {
                throw new Exception("Cell does not contain an expression.");

            }
            return expressionTree.Evaluate();
        }
        catch
        {
            return 0;
        }
    }


    public List<string> InitializeExpression(string expression)
    {
        if (expressionTree == null)
        {
            expressionTree = new ExpressionTree(expression);
        }
        else
        {

            expressionTree.Initialize(expression);
        }
        return expressionTree.GetVariableNames();
    }

    public void AddVariable(string varName, double value)
    {
        this.expressionTree.SetVariable(varName, value);
    }

    public void UpdateReference(object sender, EventArgs e)
    {
        expressionTree.SetVariable(((Cell)sender).Name, ((Cell)sender).Evaluate());
        this.Value = this.Evaluate().ToString();
        this.PropertyChanged(this, new PropertyChangedEventArgs("Value"));
    }
}