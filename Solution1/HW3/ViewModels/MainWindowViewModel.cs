// <copyright file="MainWindowViewModel.cs" company="Albert Li">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace HW3.ViewModels;

using System.IO;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using ReactiveUI;

/// <summary>
/// View Model.
/// </summary>
public class MainWindowViewModel : ViewModelBase, IActivatableViewModel
{
    /// <summary>
    /// First nth fibonacci numbers.
    /// </summary>
    private string fibonacciNumbers;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
    /// View model constructor.
    /// </summary>
    public MainWindowViewModel()
    {
        this.Activator = new ViewModelActivator();
        this.fibonacciNumbers = "1: 0";
        this.WhenActivated((CompositeDisposable _) =>
        {
        });

        // Create an interaction between the view model and the view for the file to be loaded:
        this.AskForFileToLoad = new Interaction<Unit, string?>();

        this.AskForFileToSave = new Interaction<Unit, string?>();

        // Similarly to load, there is a need to create an interaction for saving into a file:
        // TODO: Your code goes here.
    }

    /// <summary>
    /// Gets View Model Activator.
    /// <return>View Model Activator.</return>
    /// </summary>
    public ViewModelActivator Activator { get; }

    /// <summary>
    /// Gets interaction for file to load from user.
    /// <return>Interaction.</return>
    /// </summary>
    public Interaction<Unit, string?> AskForFileToLoad { get; }

    /// <summary>
    /// Gets interaction for file to save from user.
    /// <return>Interaction.</return>
    /// </summary>
    public Interaction<Unit, string?> AskForFileToSave { get; }

    /// <summary>
    /// Gets string of fib numbers.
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
        var filePath = await this.AskForFileToLoad.Handle(default);
        if (filePath == null)
        {
            return;
        }

        // If the user selected a file, create the stream reader and load the text.
        var textReader = new StreamReader(filePath);
        this.LoadText(textReader);
        textReader.Close();
    }

    /// <summary>
    /// This method will be executed when the user wants to save content to a file.
    /// </summary>
    public async void SaveToFile()
    {
        await this.AskForFileToSave.Handle(default);
    }

    /// <summary>
    /// Loads the first 50 fibonacci numbers to the textbox.
    /// </summary>
    public void LoadFiftyFibonacciNumbers()
    {
        FibonacciTextReader fibReader = new FibonacciTextReader(50);
        this.FibonacciNumbers = fibReader.ReadToEnd();
    }

    /// <summary>
    /// Loads the first 100 fibonacci numbers to the textbox.
    /// </summary>
    public void LoadHundredFibonacciNumbers()
    {
        FibonacciTextReader fibReader = new FibonacciTextReader(100);
        this.FibonacciNumbers = fibReader.ReadToEnd();
    }

    /// <summary>
    /// Loads text from a .txt file to the textbox.
    /// </summary>
    /// <param name="sr">Reader to get text from a file.</param>
    private void LoadText(TextReader sr)
    {
        this.FibonacciNumbers = sr.ReadToEnd();
    }
}