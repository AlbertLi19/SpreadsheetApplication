// <copyright file="OperatorNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

internal class OperatorNode : Node
{
    public enum OperatorType
    {
        Add,
        Subtract,
        Multiply,
        Divide,
    }
}