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
        Assert.That(spreadsheet.GetCell(4, 6).RowIndex == 4);
        Assert.That(spreadsheet.GetCell(4, 6).ColumnIndex == 6);
    }
    
    [Test]
    public void EdgeCaseGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell(0, 0).RowIndex == 0);
        Assert.That(spreadsheet.GetCell(0, 0).ColumnIndex == 0);
    }
    
    [Test]
    public void ExceptionalCaseGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.Throws<NullReferenceException>(() =>
        {
            var rowIndex = spreadsheet.GetCell(0, 10).RowIndex;
        });
    }
    
    [Test]
    public void ExceptionalCaseOutOfBoundsGetCell()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.Throws<NullReferenceException>(() =>
        {
            var rowIndex = spreadsheet.GetCell(-5, -5).RowIndex;
        });
    }
    
    
    [Test]
    public void NormalCaseGetCellName()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell("B5").RowIndex == 1);
        Assert.That(spreadsheet.GetCell("B5").ColumnIndex == 5);
    }
    
    [Test]
    public void EdgeCaseGetCellName()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.That(spreadsheet.GetCell("A0").RowIndex == 0);
        Assert.That(spreadsheet.GetCell("A0").ColumnIndex == 0);
    }
    
    [Test]
    public void ExceptionalCaseOutOfBoundsGetCellName()
    {
        Spreadsheet spreadsheet = new Spreadsheet(10, 10);
        Assert.Throws<NullReferenceException>(() =>
        {
            var rowIndex = spreadsheet.GetCell("A50").RowIndex;
        });
    }
}