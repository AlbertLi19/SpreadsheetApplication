// <copyright file="ExpressionTree.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

using System.Text;

/// <summary>
/// Expression tree with operators as non-leaf nodes and values/Variables as leafs, representing an equation.
/// </summary>
public class ExpressionTree
{
    /// <summary>
    /// Root node.
    /// </summary>
    private Node root;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionTree"/> class.
    /// </summary>
    /// <param name="expression">String of expression to be calculated.</param>
    public ExpressionTree(string expression)
    {
        this.ExpressionString = expression;
        this.Initialize(expression);
        this.Variables = new Dictionary<string, double>();
    }

    /// <summary>
    /// Gets or sets the expression in the form of a string.
    /// </summary>
    public string ExpressionString
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets dictionary of variables as keys with double values.
    /// </summary>
    public Dictionary<string, double> Variables { get; set; }

    /// <summary>
    /// Adds variable to dictionary if it doesn't already exist.
    /// </summary>
    /// <param name="variableName">Name of variable as string.</param>
    /// <param name="variableValue">Value of variable as double.</param>
    public void SetVariable(string variableName, double variableValue)
    {
        if (!this.Variables.ContainsKey(variableName))
        {
            this.Variables.Add(variableName, variableValue);
        }
    }

    /// <summary>
    /// Calculates the expression by calling recursive helper method.
    /// </summary>
    /// <returns>Returns expression value as double.</returns>
    public double Evaluate()
    {
        return this.root.Evaluate();
    }

    /// <summary>
    /// Initializes tree by calling helper method.
    /// </summary>
    /// <param name="expression">Expression as a string.</param>
    public void Initialize(string expression)
    {
        this.root = this.InitializeTreeHelper(expression);
    }

    private bool IsRightAssociative(char c)
    {
        return c == '^';
    }

    private int Precedence(char c)
    {
        if (c == '^')
        {
            return 3;
        }
        
        if (c == '*' || c == '/')
        {
            return 2;
        }

        if (c == '+' || c == '-')
        {
            return 1;
        }

        return 0;
    }

    
    /// <summary>
    /// Helper function to help calculate expression, by calculating each of the two subtrees.
    /// </summary>
    /// <param name="tempRoot">Head of subtree.</param>
    /// <returns>Returns value of subexpression as double.</returns>
    private double RecursiveEvaluate(Node tempRoot)
    {
        /*
        if (tempRoot == null)
        {
            return 0;
        }

        if (tempRoot is OperatorNode opNode) // so has two children
        {
            double leftVal = this.RecursiveEvaluate(opNode.Left);
            double rightVal = this.RecursiveEvaluate(opNode.Right);
            if (opNode.Operator == '+')
            {
                return leftVal + rightVal;
            }
            else if (opNode.Operator == '-')
            {
                return leftVal - rightVal;
            }
            else if (opNode.Operator == '*')
            {
                return leftVal * rightVal;
            }
            else if (opNode.Operator == '/')
            {
                return leftVal / rightVal;
            }
        }
        else if (tempRoot is VariableNode varNode)
        {
            string varName = varNode.VariableName;
            if (this.Variables.ContainsKey(varName))
            {
                return this.Variables[varName];
            }
        }
        else if (tempRoot is ConstantNode constNode)
        {
            return constNode.Value;
        }

        return 0;
        */
        return 0;
    }

    private string ToPostfix(string expression)
    {
        Stack<string> stack = new Stack<string>();
        string postfix = "";
        for (int i = 0; i < expression.Length; i++)
        {
            char c = expression[i];
            if (IsNumber(c) || IsLetter(c))
            {
                string tempString = "";
                while (i < expression.Length && (IsNumber(expression[i]) || IsLetter(expression[i])))
                {
                    tempString += expression[i];
                    i++;
                }

                i--; // we need to go back one index to the last index of the variable/constant
                postfix += tempString;
            }
            else if (c == '(')
            {
                stack.Push(c.ToString());
            }
            else if (c == ')')
            {
                while (stack.Count > 0 && stack.Peek() != "(")
                {
                    postfix += stack.Pop(); // print from the stack till the matching bracket is found
                }

                stack.Pop(); // discard the left paren
            }
            else
            {
                while (stack.Count > 0 && stack.Peek() != "(" && (Precedence(stack.Peek()) > Precedence(expression[i]) || (Precedence(stack.Peek()) == Precedence(expression[i]) && !IsRightAssociative(expression[i]))))
                {
                    postfix += stack.Pop(); // done parsing, pop and print all from stack
                }
                stack.Push(c.ToString());
            }
        }

        while (stack.Count > 0)
        {
            postfix += stack.Pop();
        }
        return postfix;
    }

    private int Precedence(string c)
    {
        if (c == "+" || c == "-")
        {
            return 1;
        }

        if (c == "*" || c == "/")
        {
            return 2;
        }

        if (c == "^")
        {
            return 3;
        }

        return 0;
    }

    /// <summary>
    /// Helper to initialize tree in while loop.
    /// </summary>
    /// <param name="expression">Expression as a string.</param>
    /// <returns>Returns the root node of the initialized tree.</returns>
    private Node InitializeTreeHelper(string expression)
    {
        /*
        int i = 0;
        Node newRoot = null;
        while (i < expression.Length)
        {
            if (this.IsNumber(expression[i]))
            {
                StringBuilder sb = new StringBuilder();
                while (i < expression.Length && (this.IsNumber(expression[i]) || expression[i] == '.'))
                {
                    sb.Append(expression[i]);
                    i++;
                }

                var newConstant = new ConstantNode();
                newConstant.Value = Convert.ToDouble(sb.ToString());
                if (newRoot == null)
                {
                    newRoot = newConstant;
                }
                else
                {
                    if (newRoot is OperatorNode opNode)
                    {
                        ((OperatorNode)newRoot).Right = newConstant; // will throw exception if not operator
                    }
                }
            }
            else if (this.IsLetter(expression[i]))
            {
                StringBuilder sb = new StringBuilder();
                while (i < expression.Length && !this.IsOperator(expression[i]))
                {
                    sb.Append(expression[i]);
                    i++;
                }

                var newVariable = new VariableNode();
                newVariable.VariableName = sb.ToString();
                if (newRoot == null)
                {
                    newRoot = newVariable;
                }
                else
                {
                    if (newRoot is OperatorNode opNode)
                    {
                        ((OperatorNode)newRoot).Right = newVariable; // will throw exception if not operator
                    }
                }
            }
            else
            {
                OperatorNode opNode = new OperatorNode(expression[i]);
                opNode.Left = newRoot;
                newRoot = opNode;
                i++;
            }
        }

        return newRoot;
        */
        return null;
    }

    /// <summary>
    /// Checks if character is a number.
    /// </summary>
    /// <param name="c">Character to check.</param>
    /// <returns>Returns whether char is a number.</returns>
    private bool IsNumber(char c)
    {
        return c >= '0' && c <= '9';
    }

    /// <summary>
    /// Checks if character is a letter.
    /// </summary>
    /// <param name="c">Character to check.</param>
    /// <returns>Returns if char is operator or not.</returns>
    private bool IsLetter(char c)
    {
        return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    }

    /// <summary>
    /// Checks if character is an operator.
    /// </summary>
    /// <param name="c">Character to check.</param>
    /// <returns>Returns if char is operator or not.</returns>
    private bool IsOperator(char c)
    {
        return c == '*' || c == '/' || c == '+' || c == '-';
    }

}