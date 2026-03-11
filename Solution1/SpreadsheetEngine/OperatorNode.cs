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
    
    public OperatorType Operator { get; }

    public OperatorNode(char c) : base()
    {
        if (c == '+')
        {
            Operator = OperatorType.Add;
        }
        else if (c == '-')
        {
            Operator = OperatorType.Subtract;
        }
        else if (c == '*')
        {
            Operator = OperatorType.Multiply;
        }
        else if (c == '/')
        {
            Operator = OperatorType.Divide;
        }
        else
        {
            Operator = OperatorType.Add; // need another way to handle other operators
        }
    }
}