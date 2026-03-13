// <copyright file="ExpressionTreeTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngineTests;

using NUnit.Framework;
using SpreadsheetEngine;

public class ExpressionTreeTests
{
    [Test]
    public void NormalCaseAddition()
    {
        ExpressionTree tree = new ExpressionTree("2+3");
        Assert.That(tree.Evaluate(), Is.EqualTo(5));
    }
    
    [Test]
    public void NormalCaseSubtraction()
    {
        ExpressionTree tree = new ExpressionTree("2-3");
        Assert.That(tree.Evaluate(), Is.EqualTo(-1));
    }
    
    [Test]
    public void NormalCaseDivision()
    {
        ExpressionTree tree = new ExpressionTree("9/3");
        Assert.That(tree.Evaluate(), Is.EqualTo(3.0));
    }
    
    [Test]
    public void NormalCaseMultipleOperands()
    {
        ExpressionTree tree = new ExpressionTree("2-3-4-5");
        Assert.That(tree.Evaluate(), Is.EqualTo(-10));
    }
    
    [Test]
    public void NormalCaseMultipleMultiplyOperands()
    {
        ExpressionTree tree = new ExpressionTree("16/8/2");
        Assert.That(tree.Evaluate(), Is.EqualTo(1));
    }
    
    
    
    [Test]
    public void NormalCaseMultiplyThenAdd()
    {
        ExpressionTree tree = new ExpressionTree("2*3+4+5");
        Assert.That(tree.Evaluate(), Is.EqualTo(15));
    }
    
    [Test]
    public void Test()
    {
        ExpressionTree tree = new ExpressionTree("2-3+4+5");
        Assert.That(tree.Evaluate(), Is.EqualTo(8));
    }

    
    [Test]
    public void NormalCaseAddThenMultiply()
    {
        ExpressionTree tree = new ExpressionTree("2+3+4*5");
        Assert.That(tree.Evaluate(), Is.EqualTo(25));
    }
    
    [Test]
    public void NormalCaseVariables()
    {
        ExpressionTree tree = new ExpressionTree("2+3+A2+a3");
        tree.SetVariable("A2", 5.5);
        tree.SetVariable("a3", 2.2);
        Assert.That(tree.Evaluate(), Is.EqualTo(12.7));
    }
    
    [Test]
    public void EdgeCase()
    {
        ExpressionTree tree = new ExpressionTree("");
        Assert.That(tree.Evaluate(), Is.EqualTo(0));
    }
    
    [Test]
    public void ExceptionalCaseMissingMiddleVal()
    {
        ExpressionTree tree = new ExpressionTree("2++3");
        Assert.Throws<Exception>(() =>
        {
            tree.Evaluate();
        });
    }
    
    [Test]
    public void ExceptionalCaseMissingEndVal()
    {
        ExpressionTree tree = new ExpressionTree("2+");
        Assert.Throws<Exception>(() =>
        {
            tree.Evaluate();
        });
    }
    
    [Test]
    public void ExceptionalCaseMissingVariablel()
    {
        ExpressionTree tree = new ExpressionTree("2+A");
        Assert.Throws<Exception>(() =>
        {
            tree.Evaluate();
        });
    }
    
}