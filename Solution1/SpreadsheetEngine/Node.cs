// <copyright file="Node.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Data;

namespace SpreadsheetEngine;

/// <summary>
/// Abstract node, never instantiated, for expression tree.
/// </summary>
public abstract class Node
{
    public abstract double Evaluate();
}