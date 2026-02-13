// <copyright file="FibonacciTextReader.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace HW3;

using System.IO;
using System.Numerics;

/// <summary>
/// 
/// </summary>
public class FibonacciTextReader : TextReader
{
    private int currentLine;

    private readonly int maxLines;

    private BigInteger prevFib;

    private BigInteger currentFib;
    
    public FibonacciTextReader(int maxLines)
    {
        this.maxLines = maxLines;
        this.currentLine = 1;
        this.prevFib = 0;
        this.currentFib = 1;
    }

    public override string ReadLine()
    {
        if (this.currentLine == 1 && this.maxLines >= 1)
        {
            this.currentLine++;
            return "1: 0\n";
        }
        if (this.currentLine == 2 && this.maxLines >= 2)
        {
            this.currentLine++;
            return "2: 1\n";
        }
        if (this.currentLine > this.maxLines)
        {
            return null;
        }

        BigInteger result = this.prevFib + this.currentFib;
        this.prevFib = this.currentFib;
        this.currentFib = result;
        this.currentLine++;
        return (this.currentLine - 1).ToString() + ": " + result.ToString() + "\n";
    }

    public override string ReadToEnd()
    {
        return "";
    }
}