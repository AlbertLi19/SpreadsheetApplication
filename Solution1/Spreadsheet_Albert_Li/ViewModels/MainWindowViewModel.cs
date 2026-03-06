using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Common;
using Avalonia.Controls;
using ReactiveUI;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Threading;
using Avalonia.Data;
using Avalonia.Interactivity;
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

    
    public void ClickHandler()
    {
        Random rand = new Random();
        for (int i = 0; i < 50; i++)
        {
            int row = rand.Next(0, 50);
            int column = rand.Next(0, 26);
            this._spreadsheet.GetCell(row, column).Text = "Hello World!";
        }

        for (int i = 0; i < 50; i++)
        {
            this._spreadsheet.GetCell(i, 1).Text = "This is Cell B" + (i + 1);
        }

        for (int i = 0; i < 50; i++)
        {
            this._spreadsheet.GetCell(i, 0).Text = "=B" + (i + 1);
        }
    }

    public MainWindowViewModel()
    {
        this.Activator = new ViewModelActivator();
        InitializeSpreadsheet();
        _spreadsheet.PropertyChanged += this.WindowPropertyChanged; // subscribe to spreadsheet change event
        //this.ClickHandler(this, null);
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

    private void WindowPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.SpreadsheetData))
        {
            
        }
    }



    public ViewModelActivator Activator { get; }
}