// <copyright file="ConstantNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// Node in tree representing a constant double value.
/// </summary>
internal class ConstantNode : Node
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConstantNode"/> class.
    /// </summary>
    /// <param name="value">Value of constant as double.</param>
    internal ConstantNode(double value)
    {
        this.Value = value;
    }

    /// <summary>
    /// Gets or sets the value of the constant as a double.
    /// </summary>
    private double Value { get; set; }

    /// <summary>
    /// Gets the value of the constant.
    /// </summary>
    /// <returns>Value of constant as double.</returns>
    public override double Evaluate()
    {
        return this.Value;
    }
}