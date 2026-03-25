// <copyright file="ConstantNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;


/// <summary>
/// Node in tree representing a constant double value.
/// </summary>
internal class ConstantNode : Node
{
    internal double Value { get; set; }

    public override double Evaluate()
    {
        return Value;
    }

    internal ConstantNode(double value)
    {
        this.Value = value;
    }
    
    
}