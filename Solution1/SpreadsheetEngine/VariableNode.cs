// <copyright file="VariableNode.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// Node in tree representing a variable, by name.
/// </summary>
internal class VariableNode : Node
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VariableNode"/> class.
    /// </summary>
    /// <param name="dict">Reference to ExpressionTree Variable dict.</param>
    /// <param name="variableName">Name of variable as a string.</param>
    public VariableNode(Dictionary<string, double> dict, string variableName)
    {
        this.Dict = dict;
        this.VariableName = variableName;
    }

    /// <summary>
    /// Gets or sets the name of the variable represented by the node.
    /// </summary>
    public string VariableName { get; set; }

    /// <summary>
    /// Gets the reference to ExpressionTree Variable dict.
    /// </summary>
    private Dictionary<string, double> Dict { get; }

    /// <summary>
    /// Gets the value of the variable by finding its value from the dict.
    /// </summary>
    /// <returns>Value of variable as a double.</returns>
    public override double Evaluate()
    {
        try
        {
            if (!this.Dict.ContainsKey(this.VariableName))
            {
                throw new Exception("Variable not found in dict.");
            }

            return this.Dict[this.VariableName];
        }
        catch
        {
            return 0;
        }
    }
}