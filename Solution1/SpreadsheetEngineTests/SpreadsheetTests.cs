namespace SpreadsheetEngineTests;
using SpreadsheetEngine;
using NUnit.Framework;

public class SpreadsheetTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void NormalCaseGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell(4, 6).rowIndex == 4);
        Assert.That(spreadsheet.GetCell(4, 6).columnIndex == 6);
    }
    
    [Test]
    public void EdgeCaseGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell(10, 10).rowIndex == 10);
        Assert.That(spreadsheet.GetCell(10, 10).columnIndex == 10);
    }
    
    [Test]
    public void ExceptionalCaseGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.Throws<NullReferenceException>(() =>
        {
            var rowIndex = spreadsheet.GetCell(0, 10).rowIndex;
        });
    }
    
    [Test]
    public void ExceptionalCaseOutOfBoundsGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.Throws<NullReferenceException>(() =>
        {
            var rowIndex = spreadsheet.GetCell(-5, -5).rowIndex;
        });
    }
}