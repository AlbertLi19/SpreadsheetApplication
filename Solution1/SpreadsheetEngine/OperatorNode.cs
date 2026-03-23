// <copyright file="OperatorNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;


/// <summary>
/// Node in tree representing an operator, with two child nodes.
/// </summary>
internal abstract class OperatorNode : Node
{
    internal OperatorNode(char c)
    {
        this.Operator = c;
        this.Left = this.Right = null;
    }

    public char Operator { get; set; }

    /// <summary>
    /// Gets or sets left child.
    /// </summary>
    public Node? Left { get; set; }

    /// <summary>
    /// Gets or sets right child.
    /// </summary>
    public Node? Right { get; set; }

    /// <summary>
    /// Method to compare order of operations.
    /// </summary>
    /// <returns>Order of operations importance of current operation.</returns>
    public int OperatorPrecedence()
    {
        if (this.Operator == '*' || this.Operator == '/')
        {
            return 2;
        }
        else if (this.Operator == '+' || this.Operator == '-')
        {
            return 1;
        }

        return 0;
    }

    public override double Evaluate()
    {
        return 0;
    }
}