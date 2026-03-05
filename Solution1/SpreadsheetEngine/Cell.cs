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
            this.OnPropertyChanged(value);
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
        protected set {this.Value = value; }
    }


    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}