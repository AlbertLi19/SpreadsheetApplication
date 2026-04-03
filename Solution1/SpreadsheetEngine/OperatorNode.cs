// <copyright file="OperatorNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Runtime.InteropServices.Marshalling;

namespace SpreadsheetEngine;

/// <summary>
/// Node in tree representing an operator, with two child nodes.
/// </summary>
internal abstract class OperatorNode : Node
{
    /// <summary>
    /// Gets operator as char.
    /// </summary>
    internal static char Operator { get; }

    /// <summary>
    /// Gets precedence as int.
    /// </summary>
    internal abstract int Precedence { get; }

    /// <summary>
    /// Gets or sets left child.
    /// </summary>
    internal Node? Left { get; set; }

    /// <summary>
    /// Gets or sets right child.
    /// </summary>
    internal Node? Right { get; set; }

    /*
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
    */

    /// <summary>
    /// Evaluates the value of the expression tree with the current operator node as the root.
    /// </summary>
    /// <returns>Performs operator on left subtree and right subtree, and returns result.</returns>
    public abstract override double Evaluate();
}