// <copyright file="ExpressionTree.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text;

namespace SpreadsheetEngine;

public class ExpressionTree
{
    private Node _root;

    public Dictionary<string, double> variables { get; set; }
    
    public ExpressionTree(string expression)
    {
        _root = RecursiveInitializeTree(expression, null);

    }

    public void SetVariable(string variableName, double variableValue)
    {
        // TODO Sets the specified variable within the ExpressionTree variables dictionary
    }

    public double Evaluate()
    {
        // TODO Implement this method with no parameters that evaluates the expression to a double
        // value
        return 0;
    }

    private Node RecursiveInitializeTree(string expression, Node? tempRoot)
    {
        // if expression done
        if (expression == null || expression == "")
        {
            return tempRoot;
        }

        // if new number to be added
        if (IsNumber(expression[0]))
        {
            StringBuilder sb = new StringBuilder();
            int i = 0;

            // keep counting while digits or a decimal point
            // error checking needed down the line for multiple decimals
            while (IsNumber(expression[i]) || expression[i] == '.')
            {
                sb.Append(expression[i]);
            }

            var newVariable = new ConstantNode(Convert.ToDouble(sb.ToString()));
            return RecursiveInitializeTree(expression.Substring(i), newVariable);
        }

        // if new variable to be added
        if (IsLetter(expression[0]))
        {
            StringBuilder sb = new StringBuilder();
            int i = 0;
            while (!IsOperator(expression[i]))
            {
                sb.Append(expression[i]);
            }
            var newVariable = new VariableNode(sb.ToString());
            return RecursiveInitializeTree(expression.Substring(i), newVariable);
        }
        
        // if multiplication/division operator
        if (expression[0] == '*' || expression[0] == '/')
        {
            // tempRoot cannot be null here or else two operands in a row
            if (tempRoot == null)
            {
                throw new NullReferenceException();
            }
            
            var newOperator = new OperatorNode(expression[0]);
            newOperator.Left = tempRoot.Right;
            newOperator.Right = RecursiveInitializeTree(expression.Substring(1), null);

            tempRoot.Right = newOperator;
            return tempRoot;
        }

        // if addition/subtraction operator
        if (expression[0] == '+' || expression[0] == '-')
        {
            var newOperator = new OperatorNode(expression[0]);
            newOperator.Left = tempRoot;
            newOperator.Right = RecursiveInitializeTree(expression.Substring(1), null);
            return newOperator;
        }

        return null;
    }

    private bool IsNumber(char c)
    {
        return c >= '0' && c <= '9';
    }

    private bool IsLetter(char c)
    {
        return c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z';
    }
    
    private bool IsOperator(char c)
    {
        return c == '*' || c == '/' || c == '+' || c == '-';
    }
    
}