using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace SpreadsheetEngine;

public abstract class Cell : INotifyPropertyChanged
{
    protected string value;

    private string stringName;
    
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
            PropertyChanged(this, new PropertyChangedEventArgs("Value"));
            
        }
    }

    protected Cell(int rowIndex, int columnIndex)
    {
        this.rowIndex = rowIndex;
        this.columnIndex = columnIndex;
        var sb = new StringBuilder();
        sb.Append(rowIndex + 'A');
        sb.Append(columnIndex);
        this.stringName = sb.ToString();
    }

    public string Value
    {
        get { return this.value; }
        internal set {this.value = value; }
    }


    public event PropertyChangedEventHandler? PropertyChanged = delegate { };


}