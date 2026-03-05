using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Common;
using Avalonia.Controls;
using ReactiveUI;
using System.IO;
using System.Linq;
using System.Reactive;
using Avalonia.Data;
using SpreadsheetEngine;

namespace Spreadsheet_Albert_Li.ViewModels;

public class MainWindowViewModel : ViewModelBase, IActivatableViewModel
{
    private Spreadsheet _spreadsheet;
    
    private List<List<Cell>> _spreadsheetData;
    
    public ObservableCollection<List<Cell>> CellCollection { get; protected set; }

    public MainWindowViewModel()
    {
        this.Activator = new ViewModelActivator();
        InitializeSpreadsheet();
    }

    public void InitializeDataGrid(DataGrid dataGrid)
    {
        
        for (int i = 0; i < 26; i++)
        {
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = (char)('A' + i),
                Binding = new Binding("Value"),
            });
        }
    }

    public void InitializeSpreadsheet()
    {
        const int rowCount = 50;
        const int columnCount = 'Z' - 'A' + 1;

        _spreadsheet = new Spreadsheet(rowCount, columnCount);
        _spreadsheet.PropertyChanged += this.WindowPropertyChanged; // subscribe to spreadsheet change event
        _spreadsheetData = new List<List<Cell>>(rowCount);
        foreach (var rowIndex in Enumerable.Range(0, rowCount))
        {
            var columns = new List<Cell>(columnCount);
            foreach (var columnIndex in Enumerable.Range(0, columnCount))
            {
                columns.Add(_spreadsheet.Cells[rowIndex, columnIndex]);
            }
            
            _spreadsheetData.Add(columns);
        }
        CellCollection =  new ObservableCollection<List<Cell>>(_spreadsheetData);
    }

    private void WindowPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        
    }

    public ViewModelActivator Activator { get; }
}