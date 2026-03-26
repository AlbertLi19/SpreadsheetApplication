// <copyright file="VariableNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;


/// <summary>
/// Node in tree representing a variable, by name.
/// </summary>
internal class VariableNode : Node
{
    private Dictionary<string, double> Dict { get; }

    public string VariableName { get; set; }

    public override double Evaluate()
    {
        if (this.Dict.ContainsKey(VariableName))
        {
            return Dict[this.VariableName];
        }

        return 0;
    }

    public VariableNode(Dictionary<string, double> dict, string variableName)
    {
        this.Dict = dict;
        this.VariableName = variableName;
    }
}