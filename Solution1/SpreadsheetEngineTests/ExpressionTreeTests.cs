// <copyright file="ExpressionTreeTests.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngineTests;

using NUnit.Framework;
using SpreadsheetEngine;

/// <summary>
/// Test cases for expression tree.
/// </summary>
public class ExpressionTreeTests
{
    /// <summary>
    /// Addition.
    /// </summary>
    [Test]
    public void NormalCaseAddition()
    {
        ExpressionTree tree = new ExpressionTree("2+3.4");
        Assert.That(tree.Evaluate(), Is.EqualTo(5.4));
    }

    /// <summary>
    /// Subtraction.
    /// </summary>
    [Test]
    public void NormalCaseSubtraction()
    {
        ExpressionTree tree = new ExpressionTree("2-3.5");
        Assert.That(tree.Evaluate(), Is.EqualTo(-1.5));
    }

    /// <summary>
    /// Division.
    /// </summary>
    [Test]
    public void NormalCaseDivision()
    {
        ExpressionTree tree = new ExpressionTree("9/3");
        Assert.That(tree.Evaluate(), Is.EqualTo(3.0));
    }

    /// <summary>
    /// Multiple operands, all subtract.
    /// </summary>
    [Test]
    public void NormalCaseAddThenSubtract()
    {
        ExpressionTree tree = new ExpressionTree("2+3-4-5");
        Assert.That(tree.Evaluate(), Is.EqualTo(-4));
    }

    /// <summary>
    /// Multiple multiply.
    /// </summary>
    [Test]
    public void NormalCaseMultipleMultiplyOperands()
    {
        ExpressionTree tree = new ExpressionTree("1*2*8*4");
        Assert.That(tree.Evaluate(), Is.EqualTo(64));
    }

    /// <summary>
    /// Multiple divide.
    /// </summary>
    [Test]
    public void NormalCaseMultipleDivisionOperands()
    {
        ExpressionTree tree = new ExpressionTree("16/8/2");
        Assert.That(tree.Evaluate(), Is.EqualTo(1));
    }

    /// <summary>
    /// Add then multiply.
    /// </summary>
    [Test]
    public void NormalCaseAddThenMultiply()
    {
        ExpressionTree tree = new ExpressionTree("2+3*4");
        Assert.That(tree.Evaluate(), Is.EqualTo(14));
    }

    /// <summary>
    /// Multiple divide.
    /// </summary>
    [Test]
    public void NormalCaseMultiplyThenAdd()
    {
        ExpressionTree tree = new ExpressionTree("2*3+4");
        Assert.That(tree.Evaluate(), Is.EqualTo(10));
    }

    /// <summary>
    /// Multiple divide.
    /// </summary>
    [Test]
    public void NormalCaseClearVariable()
    {
        ExpressionTree tree = new ExpressionTree("a");
        tree.SetVariable("a", 2);
        tree.Initialize("a");
        tree.SetVariable("a", 3);
        Assert.That(tree.Evaluate(), Is.EqualTo(3));
    }

    /// <summary>
    /// Multiple divide.
    /// </summary>
    [Test]
    public void NormalCaseParen()
    {
        ExpressionTree tree = new ExpressionTree("((2+3)*4+7)/(4-1)");
        Assert.That(tree.Evaluate(), Is.EqualTo(9));
    }

    /// <summary>
    /// Multiple divide.
    /// </summary>
    [Test]
    public void NormalCaseAddAndSubtract()
    {
        ExpressionTree tree = new ExpressionTree("2+3-4+5-6+7-8+9");
        Assert.That(tree.Evaluate(), Is.EqualTo(8));
    }

    /// <summary>
    /// Test case for variable names, including with upper and lowercase and numbers in variable names.
    /// </summary>
    [Test]
    public void NormalCaseVariables()
    {
        ExpressionTree tree = new ExpressionTree("2+3+A2+a3");
        tree.SetVariable("A2", 5.5);
        tree.SetVariable("a3", 2.2);
        Assert.That(tree.Evaluate(), Is.EqualTo(12.7));
    }

    /// <summary>
    /// Test case for variable names, including with upper and lowercase and numbers in variable names.
    /// </summary>
    [Test]
    public void EdgeCaseVariables()
    {
        ExpressionTree tree = new ExpressionTree("2+3+A2+a3");
        tree.SetVariable("A2", 5.5);
        Assert.That(tree.Evaluate(), Is.EqualTo(10.5));
    }

    /// <summary>
    /// Empty tree.
    /// </summary>
    [Test]
    public void EdgeCase()
    {
        ExpressionTree tree = new ExpressionTree(string.Empty);
        Assert.That(tree.Evaluate(), Is.EqualTo(0));
    }

    /// <summary>
    /// Two operators in a row.
    /// </summary>
    [Test]
    public void ExceptionalCaseMissingMiddleVal()
    {
        ExpressionTree tree = new ExpressionTree("2++3");
        Assert.That(tree.Evaluate(), Is.EqualTo(0));
        //Assert.Throws<InvalidOperationException>(() => new ExpressionTree("2++3"));
    }

    /// <summary>
    /// Missing constant.
    /// </summary>
    [Test]
    public void ExceptionalCaseMissingEndVal()
    {
        ExpressionTree tree = new ExpressionTree("2+");
        Assert.That(tree.Evaluate(), Is.EqualTo(0));
        //Assert.Throws<InvalidOperationException>(() => new ExpressionTree("2+"));
    }

    /// <summary>
    /// Missing variable value in dictionary.
    /// </summary>
    [Test]
    public void EdgeCaseMissingVariable()
    {
        ExpressionTree tree = new ExpressionTree("2+A");
        Assert.That(tree.Evaluate(), Is.EqualTo(2));
    }

    /// <summary>
    /// Tests that the GetVariableNames method correctly identifies all variable names in a typical expression.
    /// </summary>
    /// <remarks>This test verifies that variable names are accurately extracted from the expression
    /// "a2+a3-b5" and that the resulting collection contains exactly the expected variables.</remarks>
    [Test]
    public void NormalCaseFindVariableNames()
    {
        ExpressionTree tree = new ExpressionTree("a2+a3-b5");
        var arr = tree.GetVariableNames();
        Assert.That(arr.Contains("a3") && arr.Contains("a2") && arr.Contains("b5") && arr.Count == 3);
    }
    
    /// <summary>
    /// Tests that the GetVariableNames method returns an empty collection when the expression contains no variables.
    /// </summary>
    /// <remarks>This test verifies that expressions consisting only of numeric literals and operators do not
    /// produce any variable names. It helps ensure correct handling of edge cases where no variables are present in the
    /// input expression.</remarks>
    [Test]
    public void EdgeCaseFindVariableNames()
    {
        ExpressionTree tree = new ExpressionTree("3+4-5");
        var arr = tree.GetVariableNames();
        Assert.That(arr.Count == 0);
    }
}