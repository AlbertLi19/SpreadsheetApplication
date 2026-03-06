using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ReactiveUI.Avalonia;
using Spreadsheet_Albert_Li.ViewModels;

namespace Spreadsheet_Albert_Li.Views;

public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += (sender, args) =>
        {
            if (DataContext is MainWindowViewModel viewModel)
                viewModel.InitializeDataGrid(this.SpreadsheetDataGrid);
        };

        // header for the rows
        this.SpreadsheetDataGrid.LoadingRow += (sender, args) =>
        {
            args.Row.Header = args.Row.Index + 1;
        };
    }


    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }
}