// <copyright file="ConstantNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

internal class ConstantNode : Node
{
    public double Value { get; } = 0.0;

    public ConstantNode(double value) : base()
    {
        this.Value = value;
    }
}