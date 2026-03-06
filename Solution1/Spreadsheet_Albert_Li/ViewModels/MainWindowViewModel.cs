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
    
    private ObservableCollection<CellRow> spreadsheetData;

    public ObservableCollection<CellRow> SpreadsheetData
    {
        get { return spreadsheetData; }
        set { this.RaiseAndSetIfChanged(ref spreadsheetData, value); }
    }
    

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
                Binding = new Binding($"Cells[{i}].Text"),
            });
        }
    }

    public void InitializeSpreadsheet()
    {
        const int rowCount = 50;
        const int columnCount = 'Z' - 'A' + 1;

        _spreadsheet = new Spreadsheet(rowCount, columnCount);
        _spreadsheet.PropertyChanged += this.WindowPropertyChanged; // subscribe to spreadsheet change event
        spreadsheetData = new ObservableCollection<CellRow>();
        
        
        foreach (var rowIndex in Enumerable.Range(0, rowCount))
        {
            var row = new Cell[columnCount];
            foreach (var columnIndex in Enumerable.Range(0, columnCount))
            {
                row[columnIndex] = _spreadsheet.Cells[rowIndex, columnIndex];
            }
            var cellRow = new CellRow(row);
            spreadsheetData.Add(cellRow);
        }
    }

    private void WindowPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        
    }

    public ViewModelActivator Activator { get; }
}