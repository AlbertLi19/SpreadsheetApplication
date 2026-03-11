// <copyright file="Node.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

internal abstract class Node
{
    internal Node? Left { get; set; }

    internal Node? Right { get; set; }
}