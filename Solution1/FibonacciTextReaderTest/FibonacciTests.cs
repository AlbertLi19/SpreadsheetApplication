// <copyright file="FibonacciTests.cs" company="Albert Li">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace FibonacciTextReaderTest;

using HW3;

/// <summary>
/// Test cases for FibonacciTextReader.
/// </summary>
public class FibonacciTests
{
    /// <summary>
    /// Normal case, first fib.
    /// </summary>
    [Test]
    public void NormalCaseFirstReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(10);
        Assert.That(reader.ReadLine(), Is.EqualTo("1: 0\n"));
    }

    /// <summary>
    /// Normal case, 2nd fib.
    /// </summary>
    [Test]
    public void NormalCaseSecondReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(10);
        reader.ReadLine();
        Assert.That(reader.ReadLine(), Is.EqualTo("2: 1\n"));
    }

    /// <summary>
    /// Normal case, 5th fib.
    /// </summary>
    [Test]
    public void NormalCaseFibReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(10);
        reader.ReadLine(); // 0
        reader.ReadLine(); // 1
        reader.ReadLine(); // 1
        reader.ReadLine(); // 2
        Assert.That(reader.ReadLine(), Is.EqualTo("5: 3\n"));
    }

    /// <summary>
    /// Normal case, readtoend of 7 fibs.
    /// </summary>
    [Test]
    public void NormalCaseReadToEnd()
    {
        FibonacciTextReader reader = new FibonacciTextReader(7);
        Assert.That(reader.ReadToEnd(), Is.EqualTo("1: 0\n2: 1\n3: 1\n4: 2\n5: 3\n6: 5\n7: 8\n"));
    }

    /// <summary>
    /// Normal case, readline for 3 of 3 fib numbers.
    /// </summary>
    [Test]
    public void NormalCaseFullReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(3);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(reader.ReadLine(), Is.EqualTo("1: 0\n"));
            Assert.That(reader.ReadLine(), Is.EqualTo("2: 1\n"));
            Assert.That(reader.ReadLine(), Is.EqualTo("3: 1\n"));
        }
    }

    /// <summary>
    /// Edge case, 0 max lines.
    /// </summary>
    [Test]
    public void EdgeCaseReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(0);
        Assert.That(reader.ReadLine(), Is.EqualTo(null));
    }

    /// <summary>
    /// Edge case, negative max lines.
    /// </summary>
    [Test]
    public void EdgeCaseNegativeReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(-5);
        Assert.That(reader.ReadLine(), Is.EqualTo(null));
    }

    /// <summary>
    /// Edge case, readtoend of 0 max lines.
    /// </summary>
    [Test]
    public void EdgeCaseReadToEnd()
    {
        FibonacciTextReader reader = new FibonacciTextReader(0);
        Assert.That(reader.ReadToEnd(), Is.EqualTo(null));
    }

    /// <summary>
    /// Exceptional case, FibonacciTextReader is null.
    /// </summary>
    [Test]
    public void ExceptionalCaseReadLine()
    {
        FibonacciTextReader reader = null;
        Assert.Throws<NullReferenceException>(() =>
        {
            // supposed to be null reference here
            reader.ReadLine();
        });
    }
}