// <copyright file="FibonacciTextReader.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace HW3;

using System.IO;
using System.Numerics;
using System.Text;

/// <summary>
/// Class to generate fibonacci numbers.
/// </summary>
public class FibonacciTextReader : TextReader
{
    /// <summary>
    /// Max number of fibonacci numbers to display.
    /// </summary>
    private readonly int maxLines;

    /// <summary>
    /// Number of the current fibonacci number (if currentLine = 5, then the fib would be 3).
    /// </summary>
    private int currentLine;

    /// <summary>
    /// Previous fibonacci number.
    /// </summary>
    private BigInteger prevFib;

    /// <summary>
    /// Current fibonacci number.
    /// </summary>
    private BigInteger currentFib;

    /// <summary>
    /// Initializes a new instance of the <see cref="FibonacciTextReader"/> class.
    /// </summary>
    /// <param name="maxLines">Maximum number of fibonacci numbers to display.</param>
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
    public override string? ReadLine()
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

    /// <summary>
    /// Returns all remaining fibonacci numbers until the given max using
    /// ReadLine() on repeat.
    /// </summary>
    /// <returns>String of all remaining fibonacci numbers.</returns>
    public override string ReadToEnd()
    {
        var fibString = new StringBuilder();
        if (this.currentLine > this.maxLines)
        {
            // per the spec.
            return null;
        }

        while (this.currentLine <= this.maxLines)
        {
            if (this.currentLine == 1)
            {
                // Base case
                this.currentLine++;
                fibString.Append("1: 0\n");
            }
            else if (this.currentLine == 2)
            {
                // Base case #2
                this.currentLine++;
                fibString.Append("2: 1\n");
            }
            else
            {
                fibString.Append(this.currentLine);
                fibString.Append(": ");

                // here we need to change prevFib into currentFib and currentFib
                // to the sum of these values.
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