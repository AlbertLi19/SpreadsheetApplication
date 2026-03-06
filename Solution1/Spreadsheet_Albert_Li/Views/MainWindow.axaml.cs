// <copyright file="MainWindow.axaml.cs" company="Albert Li, 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Spreadsheet_Albert_Li.Views;

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ReactiveUI.Avalonia;
using Spreadsheet_Albert_Li.ViewModels;

/// <summary>
/// Main Window.
/// </summary>
public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class.
    /// </summary>
    public MainWindow()
    {
        this.InitializeComponent();
        this.DataContextChanged += (sender, args) =>
        {
            if (this.DataContext is MainWindowViewModel viewModel)
            {
                viewModel.InitializeDataGrid(this.SpreadsheetDataGrid);
            }
        };

        // header for the rows
        this.SpreadsheetDataGrid.LoadingRow += (sender, args) =>
        {
            args.Row.Header = args.Row.Index + 1;
        };
    }
}