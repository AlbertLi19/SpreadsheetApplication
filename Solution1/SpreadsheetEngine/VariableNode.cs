// <copyright file="VariableNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

internal class VariableNode : Node
{
    public string variableName;
    
    public VariableNode(string variableName) : base()
    {
        this.variableName = variableName;
    }
}