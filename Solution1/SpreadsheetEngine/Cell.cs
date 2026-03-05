using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SpreadsheetEngine;

public abstract class Cell : INotifyPropertyChanged
{
    protected string value;
    
    public int rowIndex { get; }
    
    public int columnIndex { get; }

    protected string text;

    public string Text
    {
        get { return this.text; }
        set
        {
            if (this.text == value)
            {
                return;
            }
            this.text = value;
            PropertyChanged(this, new PropertyChangedEventArgs(Text));
        }
    }

    protected Cell(int rowIndex, int columnIndex)
    {
        this.rowIndex = rowIndex;
        this.columnIndex = columnIndex;
    }

    public string Value
    {
        get { return this.value; }
        internal set {this.Value = value; }
    }


    public event PropertyChangedEventHandler? PropertyChanged =  delegate { };

}