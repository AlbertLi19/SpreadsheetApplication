// <copyright file="MainWindow.axaml.cs" company="CptS 321 Instructor">
// Copyright (c) CptS 321 Instructor. All rights reserved.
// </copyright>

namespace HW3.Views;

using System;
using System.Collections.Generic;
using System.IO;
using System.Reactive;
using System.Reactive.Disposables;
using System.Threading.Tasks;
using Avalonia.Controls;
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
        InitializeComponent();
        DataContext = new MainWindowViewModel();

        this.WhenActivated(d =>
        {
            ViewModel!.AskForFileToLoad.RegisterHandler(this.DoOpenFile);
            ViewModel!.AskForFileToSave.RegisterHandler(this.DoSaveFile);
        });
        AvaloniaXamlLoader.Load(this);
        
        // TODO: add code for saving
    }

    /*
    private Task DoOpenFile(IInteractionContext<Unit, string?> arg)
    {
        throw new NotImplementedException();
    }
    */
    
    // Use the following version of DoOpenFile if you are using Avalonia 11
    /// <summary>
    /// Opens a dialog to select a file which will be used to load content.
    /// </summary>
    /// <param name="interaction">Defines the Input/Output necessary for this workflow to complete successfully.</param>
    /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
    private async Task DoOpenFile(IInteractionContext<Unit, string> interaction)
    {
        // Get top level from the current control. Alternatively, you can use Window reference instead.
        var topLevel = TopLevel.GetTopLevel(this);

        // List of filtered types
        var fileType = new FilePickerFileType("txt");
        var fileTypes = new List<FilePickerFileType>();
        fileTypes.Add(fileType);

        // Start async operation to open the dialog.
        var filePath = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
          Title = "Open Text File",
          AllowMultiple = false,
          FileTypeFilter = fileTypes,
        });

        interaction.SetOutput(filePath.Count == 1 ? filePath[0].Path.AbsolutePath : null);
  
    }

    /// <summary>
    /// Opens a dialog to select a file in which content will be saved.
    /// </summary>
    /// <param name="interaction">Defines the Input/Output necessary for this workflow to complete successfully.</param>
    /// <param name="content"></param>
    /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
    private async Task DoSaveFile(IInteractionContext<Unit, string?> interaction)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        
        var fileType = new FilePickerFileType("txt");
        var fileTypes = new List<FilePickerFileType>();
        fileTypes.Add(fileType);

        var filePath = await topLevel.StorageProvider.SaveFilePickerAsync(
            new FilePickerSaveOptions
            {
                Title = "Save Text File",
            });

        if (filePath is not null)
        {
            await using var stream = await filePath.OpenWriteAsync();
            using var streamWriter = new StreamWriter(stream);
            await streamWriter.WriteLineAsync(content);
        }
        //interaction.SetOutput(filePath.Count == 1 ? filePath[0].Path.AbsolutePath : null);

        // TODO: your code goes here.
    }
}