// <copyright file="MainWindow.axaml.cs" company="CptS 321 Instructor">
// Copyright (c) CptS 321 Instructor. All rights reserved.
// </copyright>


namespace HW3.ViewModels;

using System.IO;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using ReactiveUI;

public class MainWindowViewModel : ViewModelBase, IActivatableViewModel
{
    public ViewModelActivator Activator { get; }
    
    private string fibonacciNumbers;
    
    
    public Interaction<Unit, string?> AskForFileToLoad { get; }
    
    public Interaction<Unit, string?> AskForFileToSave { get; }
    
    public MainWindowViewModel()
    {
        Activator = new ViewModelActivator();
        this.fibonacciNumbers = "1: 0";
        this.WhenActivated((CompositeDisposable d) =>
        {
        });
        // Create an interaction between the view model and the view for the file to be loaded:
        AskForFileToLoad = new Interaction<Unit, string?>();

        AskForFileToSave = new Interaction<Unit, string?>();
        // Similarly to load, there is a need to create an interaction for saving into a file:
        // TODO: Your code goes here.
    }

    /// <summary>
    /// This is a property that will notify the user interface when changed.
    /// </summary>
    public string FibonacciNumbers
    {
        get => this.fibonacciNumbers;
        private set => this.RaiseAndSetIfChanged(ref this.fibonacciNumbers, value);
    }

    /// <summary>
    /// This method will be executed when the user wants to load content from a file.
    /// </summary>
    public async void LoadFromFile()
    {
        // Wait for the user to select the file to load from.
        var filePath = await AskForFileToLoad.Handle(default);
        if (filePath == null) return;

        // If the user selected a file, create the stream reader and load the text.
        var textReader = new StreamReader(filePath);
        LoadText(textReader);
        textReader.Close();
    }

    public async void SaveToFile()
    {
        var filePath = await AskForFileToSave.Handle(default);
        if (filePath == null) return;
        
        

        // TODO: Implement this method.
    }


    private void LoadText(TextReader sr)
    {
        this.FibonacciNumbers = sr.ReadToEnd();
    }

    public void LoadFiftyFibonacciNumbers()
    {
        FibonacciTextReader fibReader = new FibonacciTextReader(50);
        this.FibonacciNumbers = fibReader.ReadToEnd();
    }

    public void LoadHundredFibonacciNumbers()
    {
        FibonacciTextReader fibReader = new FibonacciTextReader(100);
        this.FibonacciNumbers = fibReader.ReadToEnd();
    }
}