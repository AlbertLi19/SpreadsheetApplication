// <copyright file="SpreadsheetTests.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngineTests;

using NUnit.Framework;
using SpreadsheetEngine;

/// <summary>
/// Test class for the Spreadsheet.
/// </summary>
public class SpreadsheetTests
{
    /// <summary>
    /// Normal case, getting cell at regular location in spreadsheet.
    /// </summary>
    [Test]
    public void NormalCaseGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell(4, 6).RowIndex == 4);
        Assert.That(spreadsheet.GetCell(4, 6).ColumnIndex == 6);
    }

    /// <summary>
    /// Edge case, getting cell at corner location in spreadsheet.
    /// </summary>
    [Test]
    public void EdgeCaseGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell(0, 0).RowIndex == 0);
        Assert.That(spreadsheet.GetCell(0, 0).ColumnIndex == 0);
    }

    /// <summary>
    /// Exceptional case, getting cell at out of bounds in spreadsheet.
    /// </summary>
    [Test]
    public void ExceptionalCaseGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.Throws<NullReferenceException>(() =>
        {
            var rowIndex = spreadsheet.GetCell(0, 10).RowIndex;
        });
    }

    /// <summary>
    /// Exceptional case, getting cell at out of bounds, negative location in spreadsheet.
    /// </summary>
    [Test]
    public void ExceptionalCaseOutOfBoundsGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.Throws<NullReferenceException>(() =>
        {
            var rowIndex = spreadsheet.GetCell(-5, -5).RowIndex;
        });
    }

    /// <summary>
    /// Normal case, getting cell at regular location in spreadsheet by name.
    /// </summary>
    [Test]
    public void NormalCaseGetCellName()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell("B5").RowIndex == 4);
        Assert.That(spreadsheet.GetCell("B5").ColumnIndex == 1);
    }

    /// <summary>
    /// Edge case, getting cell at corner location in spreadsheet by name.
    /// </summary>
    [Test]
    public void EdgeCaseGetCellName()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell("A1").RowIndex == 0);
        Assert.That(spreadsheet.GetCell("A1").ColumnIndex == 0);
    }

    /// <summary>
    /// Exceptional case, getting cell at out of bounds in spreadsheet by name.
    /// </summary>
    [Test]
    public void ExceptionalCaseOutOfBoundsGetCellName()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.Throws<NullReferenceException>(() =>
        {
            var rowIndex = spreadsheet.GetCell("A50").RowIndex;
        });
    }

    /// <summary>
    /// Testing normal case of loading a spreadsheet, ensuring that the loaded spreadsheet has the same values as the saved one.
    /// </summary>
    [Test]
    public void NormalSpreadsheetLoad()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        spreadsheet.Load(new MemoryStream(File.ReadAllBytes("C://Users/Alber/Documents/add.xml")));
        Assert.That(spreadsheet.GetCell(0, 0).Value == "18");
    }

    [Test]
    public void ExceptionalSpreadsheetSelfReference()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        spreadsheet.ChangeCellText(0, 0, "=A1");
        Assert.That(spreadsheet.GetCell(0, 0).Value == "!(self reference)");
    }

    [Test]
    public void ExceptionalSpreadsheetCircularReference()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        spreadsheet.ChangeCellText(0, 0, "=A2");
        spreadsheet.ChangeCellText(0, 1, "=A1");
        Assert.That(spreadsheet.GetCell(0, 0).Value == "!(circular reference)");
    }

    [Test]
    public void ExceptionalSpreadsheetInvalidName()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        spreadsheet.ChangeCellText(0, 0, "=A2asdf");
        Assert.That(spreadsheet.GetCell(0, 0).Value == "!(circular reference)");
    }
}