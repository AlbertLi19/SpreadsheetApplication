// <copyright file="MainWindow.axaml.cs" company="Albert Li">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace HW3.Views;

using System.Collections.Generic;
using System.IO;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using HW3.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

/// <summary>
/// This class handles all necessary UI events to communicate with the view model and sub windows.
/// </summary>
public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class.
    /// </summary>
    public MainWindow()
    {
        this.InitializeComponent();
        this.DataContext = new MainWindowViewModel();

        this.WhenActivated(_ =>
        {
            // suppressing nullable
            this.ViewModel!.AskForFileToLoad.RegisterHandler(this.DoOpenFile);
            this.ViewModel!.AskForFileToSave.RegisterHandler(this.DoSaveFile);
        });
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Opens a dialog to select a file which will be used to load content.
    /// </summary>
    /// <param name="interaction">Defines the Input/Output necessary for this workflow to complete successfully.</param>
    /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
    private async Task DoOpenFile(IInteractionContext<Unit, string> interaction)
    {
        // Get top level from the current control. Alternatively, you can use Window reference instead.
        var topLevel = GetTopLevel(this);

        // List of filtered types
        var fileType = new FilePickerFileType("txt");
        var fileTypes = new List<FilePickerFileType>();
        fileTypes.Add(fileType);

        // Start async operation to open the dialog.
        // suppressed nullable
        var filePath = await topLevel!.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
        {
          Title = "Open Text File",
          AllowMultiple = false,
          FileTypeFilter = fileTypes,
        });

        // skeleton code
        interaction.SetOutput(filePath.Count == 1 ? filePath[0].Path.AbsolutePath : null);
    }

    /// <summary>
    /// Opens a dialog to select a file in which content will be saved.
    /// </summary>
    /// <param name="interaction">Defines the Input/Output necessary for this workflow to complete successfully.</param>
    /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
    private async Task DoSaveFile(IInteractionContext<Unit, string?> interaction)
    {
        var topLevel = GetTopLevel(this);

        // suppressed nullable
        var filePath = await topLevel!.StorageProvider.SaveFilePickerAsync(
            new FilePickerSaveOptions
            {
                Title = "Save Text File",
            });

        if (filePath is not null)
        {
            await using var stream = await filePath.OpenWriteAsync();
            await using var streamWriter = new StreamWriter(stream);
            if (this.DataContext is MainWindowViewModel viewModel)
            {
                await streamWriter.WriteLineAsync(viewModel.FibonacciNumbers);
            }
        }

        interaction.SetOutput(filePath?.Path.AbsolutePath);
    }
}