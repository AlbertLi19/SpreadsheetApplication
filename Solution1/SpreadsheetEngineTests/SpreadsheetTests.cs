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

    public void NormalSpreadsheetLoadSave()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        spreadsheet.GetCell(0, 0).Text = "Hello";
        spreadsheet.GetCell(1, 1).Text = "World";
        spreadsheet.Save("test.spreadsheet");
        using (var ms = new MemoryStream())
        {
            ms.Position = 0;
            var loadedSpreadsheet = new Spreadsheet(10, 10);
            loadedSpreadsheet.Load(ms);

            Assert.That(loadedSpreadsheet.GetCell(0, 0).Text == "Hello");
            Assert.That(loadedSpreadsheet.GetCell(1, 1).Text == "World");
        }
    }
}