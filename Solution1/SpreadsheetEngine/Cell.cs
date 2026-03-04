namespace SpreadsheetEngine;

public abstract class Cell
{
    public int rowIndex { get; }
    
    public int columnIndex { get; }

    protected string text;
}