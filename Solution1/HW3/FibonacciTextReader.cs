// <copyright file="FibonacciTextReader.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Text;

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

    /// <summary>
    /// Fib calculator, special cases for 1st and 2nd,
    /// and rest are calculated by adding prev two.
    /// </summary>
    /// <returns>Returns next fibonacci as a string.</returns>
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
        var fibString = new StringBuilder();
        if (this.currentLine > this.maxLines)
        {
            return null;
        }

        while (this.currentLine <= this.maxLines)
        {
            if (this.currentLine == 1)
            {
                this.currentLine++;
                fibString.Append("1: 0\n");
            }
            else if (this.currentLine == 2)
            {
                this.currentLine++;
                fibString.Append("2: 1\n");
            }
            else
            {
                fibString.Append(this.currentLine);
                fibString.Append(": ");
                var result = this.prevFib + this.currentFib;
                this.prevFib = this.currentFib;
                this.currentFib = result;
                fibString.Append(this.currentFib);
                fibString.Append("\n");
                this.currentLine++;
            }
        }

        return fibString.ToString();
    }
}