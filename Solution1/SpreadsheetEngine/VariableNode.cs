// <copyright file="VariableNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;


/// <summary>
/// Node in tree representing a variable, by name.
/// </summary>
internal class VariableNode : Node
{
    public string VariableName { get; set; }

    public override double Evaluate()
    {
        return 0;
    }
}