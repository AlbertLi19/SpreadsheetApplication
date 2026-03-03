using System.Collections.Generic;
using Avalonia.Controls;
using ReactiveUI;
using System.IO;
using System.Reactive;

namespace Spreadsheet_Albert_Li.ViewModels;

public class MainWindowViewModel : ViewModelBase, IActivatableViewModel
{
    public string Greeting { get; } = "Welcome to Avalonia!";

    public MainWindowViewModel()
    {
        this.Activator = new ViewModelActivator();
    }

    public void InitializeDataGrid(DataGrid dataGrid)
    {
        for (int i = 0; i < 26; i++)
        {
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = (char)('A' + i),
            });
        }
    }

    public void InitializeSpreadsheet()
    {
        const int rowCount = 50;
        const int columnCount = 'Z' - 'A' + 1;
        
        _spreadsheet = new Spreadsheet(rowCount, columnCount);
        _spreadsheetData = new List<List<Cell>>(rowCount);
        

    }

    public ViewModelActivator Activator { get; }
}