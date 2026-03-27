// <copyright file="ExpressionConsole.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ExpressionConsole;

using SpreadsheetEngine;

/// <summary>
/// Console application to test ExpressionTree.
/// </summary>
public static class ExpressionConsole
{
    /// <summary>
    /// Main method, runs console.
    /// </summary>
    public static void Main()
    {
        Run();
    }

    /// <summary>
    /// Helper method to print menu and get user input.
    /// </summary>
    /// <param name="expression">The current expression in infix notation.</param>
    /// <returns>User input as a number, for which option.</returns>
    private static string Menu(string expression)
    {
        Console.WriteLine("Menu (Current expression: " + expression + ")");
        Console.WriteLine(" 1: Enter a new expression");
        Console.WriteLine(" 2: Set a variable name");
        Console.WriteLine(" 3: Evaluate tree");
        Console.WriteLine(" 4: Quit");
        string input = Console.ReadLine();
        return input;
    }

    /// <summary>
    /// Helper method to run console app.
    /// </summary>
    private static void Run()
    {
        ExpressionTree expressionTree = new ExpressionTree(string.Empty);
        while (true)
        {
            string input = Menu(expressionTree.ExpressionString);
            if (input == "1")
            {
                Console.Write("Enter new expression: ");
                string newExpression = Console.ReadLine();
                expressionTree.ExpressionString = newExpression;
                expressionTree.Initialize(newExpression);
            }
            else if (input == "2")
            {
                Console.Write("Enter variable name: ");
                string newVariableName = Console.ReadLine();
                Console.Write("Enter variable value: ");
                string newVariableValue = Console.ReadLine();
                expressionTree.SetVariable(newVariableName, Convert.ToDouble(newVariableValue));
            }
            else if (input == "3")
            {
                Console.WriteLine("Expression value: " + expressionTree.Evaluate());
            }
            else
            {
                Console.WriteLine("Done");
                return;
            }
        }
    }
}