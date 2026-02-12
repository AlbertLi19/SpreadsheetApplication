// <copyright file="FibonacciTextReader.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.IO;

namespace HW3;

public class FibonacciTextReader : TextReader
{
    private int currentLine;
    public FibonacciTextReader(int maxLines)
    {
        currentLine = 0;
    }

    public override string ReadLine()
    {
        return "";
    }

    public override string ReadToEnd()
    {
        return "";
    }
}