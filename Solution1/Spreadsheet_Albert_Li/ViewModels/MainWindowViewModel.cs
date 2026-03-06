// <copyright file="MainWindowViewModel.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Spreadsheet_Albert_Li.ViewModels;

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Data;
using ReactiveUI;
using SpreadsheetEngine;

/// <summary>
/// View Model.
/// </summary>
public class MainWindowViewModel : ViewModelBase, IActivatableViewModel
{
    private Spreadsheet spreadsheet;

    private ObservableCollection<CellRow> spreadsheetData;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
    /// </summary>
    public MainWindowViewModel()
    {
        this.Activator = new ViewModelActivator();
        this.InitializeSpreadsheet();
        this.spreadsheet.PropertyChanged += this.WindowPropertyChanged; // subscribe to spreadsheet change event
    }

    /// <summary>
    /// Gets or sets ObservableCollection that holds a list of cell rows, each to be bound.
    /// </summary>
    public ObservableCollection<CellRow> SpreadsheetData
    {
        get => this.spreadsheetData;
        set => this.RaiseAndSetIfChanged(ref this.spreadsheetData, value);
    }

    /// <inheritdoc/>
    public ViewModelActivator Activator { get; }

    /// <summary>
    /// Demo to run once button clicked.
    /// </summary>
    public void ClickHandler()
    {
        Random rand = new Random();
        for (int i = 0; i < 50; i++)
        {
            int row = rand.Next(0, 50);
            int column = rand.Next(0, 26);
            this.spreadsheet.GetCell(row, column).Text = "Hello World!";
        }

        for (int i = 0; i < 50; i++)
        {
            this.spreadsheet.GetCell(i, 1).Text = "This is Cell B" + (i + 1);
        }

        for (int i = 0; i < 50; i++)
        {
            this.spreadsheet.GetCell(i, 0).Text = "=B" + (i + 1).ToString();
        }
    }

    /// <summary>
    /// Creates column headers and binds columns to cell values.
    /// </summary>
    /// <param name="dataGrid">GUI DataGrid.</param>
    public void InitializeDataGrid(DataGrid dataGrid)
    {
        for (int i = 0; i < 26; i++)
        {
            dataGrid.Columns.Add(
                new DataGridTextColumn
            {
                Header = (char)('A' + i),
                Binding = new Binding($"Cells[{i}].Value"),
            });
        }
    }

    /// <summary>
    /// Initializes spreadsheet by creating each individual cell.
    /// </summary>
    public void InitializeSpreadsheet()
    {
        const int rowCount = 52; // the button ended up truncating the last 2 rows
        const int columnCount = 'Z' - 'A' + 1;

        this.spreadsheet = new Spreadsheet(rowCount, columnCount);
        this.spreadsheetData = new ObservableCollection<CellRow>();

        foreach (var rowIndex in Enumerable.Range(0, rowCount))
        {
            var row = new Cell[columnCount];
            foreach (var columnIndex in Enumerable.Range(0, columnCount))
            {
                row[columnIndex] = this.spreadsheet.Cells[rowIndex, columnIndex];
            }

            var cellRow = new CellRow(row);
            this.spreadsheetData.Add(cellRow);
        }
    }

    private void WindowPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
    }
}