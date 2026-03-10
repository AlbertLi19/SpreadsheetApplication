// <copyright file="ExpressionTree.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Linq.Expressions;

namespace SpreadsheetEngine;

public class ExpressionTree
{
    private Node _root;

    public Dictionary<string, double> variables { get; set; }
    
    public ExpressionTree(string expression)
    {
        //TODO Implement this constructor to construct the tree from the specific expression
    }

    public void SetVariable(string variableName, double variableValue)
    {
        // TODO Sets the specified variable within the ExpressionTree variables dictionary
    }

    public double Evaluate()
    {
        // TODO Implement this method with no parameters that evaluates the expression to a double
        // value
        return 0;
    }
    
}