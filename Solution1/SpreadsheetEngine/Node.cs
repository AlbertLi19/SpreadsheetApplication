// <copyright file="Node.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// Abstract node, never instantiated, for expression tree.
/// </summary>
public abstract class Node
{
    /// <summary>
    /// Evaluates the subtree with the current node as its root.
    /// </summary>
    /// <returns>Value of subtree expression as double.</returns>
    public abstract double Evaluate();
}