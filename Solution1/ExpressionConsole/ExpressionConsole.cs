// <copyright file="ExpressionConsole.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;

namespace SpreadsheetEngine;

public static class ExpressionConsole
{
    public static void Main(string[] args)
    {
        var s = new ExpressionTree("2+3");
        //Run(tree);

    }

    private static void Run(ExpressionTree expressionTree)
    {
        while (true)
        {
            Console.WriteLine("Menu (Current expression: " + expressionTree.ExpressionString + ")");
            Console.WriteLine(" 1: Enter a new expression");
            Console.WriteLine(" 2: Set a variable name");
            Console.WriteLine(" 3: Evaluate tree");
            Console.WriteLine(" 4: Quit");
            string input = Console.ReadLine();
            if (input == "1")
            {
                
            }
            else if (input == "2")
            {
                
            }
            else if (input == "3")
            {
                
            }
            else
            {
                return;
            }
        }
    }
}