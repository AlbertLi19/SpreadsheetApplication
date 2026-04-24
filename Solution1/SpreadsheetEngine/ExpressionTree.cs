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
    /// Factory to help create OperatorNodes.
    /// </summary>
    private OperatorNodeFactory nodeFactory;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionTree"/> class.
    /// </summary>
    /// <param name="expression">String of expression to be calculated.</param>
    public ExpressionTree(string expression)
    {
        this.nodeFactory = new OperatorNodeFactory();
        this.ExpressionString = expression;
        this.Variables = new Dictionary<string, double>();
        this.Initialize(expression);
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
    private Dictionary<string, double> Variables { get; set; }

    /// <summary>
    /// Adds variable to dictionary if it doesn't already exist.
    /// </summary>
    /// <param name="variableName">Name of variable as string.</param>
    /// <param name="variableValue">Value of variable as double.</param>
    public void SetVariable(string variableName, double? variableValue)
    {
        if (variableValue != null)
        {
            if (!this.Variables.ContainsKey(variableName))
            {
                this.Variables.Add(variableName, (double)variableValue);
            }
            else
            {
                this.Variables[variableName] = (double)variableValue;
            }
        }
    }

    /// <summary>
    /// Calculates the expression by calling recursive helper method.
    /// </summary>
    /// <returns>Returns expression value as double.</returns>
    public double? Evaluate()
    {
        if (this.root == null)
        {
            return null;
        }

        return this.root.Evaluate();
    }

    /// <summary>
    /// Initializes tree by calling helper method.
    /// </summary>
    /// <param name="expression">Expression as a string.</param>
    public void Initialize(string expression)
    {
        string postfixExpression = this.ToPostfix(expression);
        this.Variables.Clear();
        this.root = this.InitializeTreeHelper(postfixExpression);
        this.ExpressionString = expression;
    }

    /// <summary>
    /// Retrieves a list of all variable names defined in the current tree.
    /// </summary>
    /// <returns>A list of strings containing the names of all variables. The list is empty if no variables are defined.</returns>
    public List<string> GetVariableNames()
    {
        Node temp = this.root;
        List<string> varNameList = new List<string>();
        this.GetVariableNamesHelper(varNameList, temp);
        return varNameList;
    }

    /// <summary>
    /// Clears all variables from the expression tree, effectively resetting the variable state. After calling this method, all
    /// temporary variable values stored in the tree will be removed, and any subsequent evaluation of the expression will treat
    /// variables as undefined unless they are set again using the SetVariable method.
    /// </summary>
    public void Clear()
    {
        if (this.Variables != null)
            this.Variables.Clear();
    }

    /// <summary>
    /// Returns if operator is right associative.
    /// </summary>
    /// <param name="c">Operator symbol as char.</param>
    /// <returns>True if operator is right associate, false if not.</returns>
    private bool IsRightAssociative(char c)
    {
        return c == '^';
    }

    /// <summary>
    /// Returns precedence of operator.
    /// </summary>
    /// <param name="c">Operator as char.</param>
    /// <returns>Int value of the operator precedence, higher int meaning higher precedence.</returns>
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
    /// Returns precedence of operator.
    /// </summary>
    /// <param name="s">Operator as a string.</param>
    /// <returns>Precedence of operator as an int, otherwise 0 if not operator.</returns>
    private int Precedence(string s)
    {
        if (s == null || s.Length == 0)
        {
            return 0;
        }

        return this.Precedence(s[0]);
    }

    /// <summary>
    /// Method to turn infix expression to postfix with spaces between operands/operators.
    /// </summary>
    /// <param name="expression">Infix expression with no spaces between operands/operators.</param>
    /// <returns>Postfix expression.</returns>
    private string ToPostfix(string expression)
    {
        try
        {
            Stack<string> stack = new Stack<string>();
            string postfix = string.Empty;
            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];
                if (this.IsNumber(c))
                {
                    string tempString = string.Empty;
                    while (i < expression.Length && (this.IsNumber(expression[i]) || expression[i] == '.'))
                    {
                        tempString += expression[i];
                        i++;
                    }

                    i--;
                    postfix += " ";
                    postfix += tempString;
                }
                else if (this.IsLetter(c))
                {
                    string tempString = string.Empty;
                    while (i < expression.Length && (this.IsLetter(expression[i]) || this.IsNumber(expression[i])))
                    {
                        tempString += expression[i];
                        i++;
                    }

                    i--;
                    postfix += " ";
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
                        postfix += " ";
                        postfix += stack.Pop();
                    }

                    if (stack.Count == 0)
                    {
                        throw new Exception("Mismatched parentheses.");
                    }

                    stack.Pop();
                }
                else
                {
                    while (stack.Count > 0 && stack.Peek() != "(" && (this.Precedence(stack.Peek()) > this.Precedence(expression[i]) || (this.Precedence(stack.Peek()) == this.Precedence(expression[i]) && !this.IsRightAssociative(expression[i]))))
                    {
                        postfix += " ";
                        postfix += stack.Pop();
                    }

                    stack.Push(c.ToString());
                }
            }

            while (stack.Count > 0)
            {
                postfix += " ";
                postfix += stack.Pop();
            }

            return postfix;
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Helper to initialize tree in while loop.
    /// </summary>
    /// <param name="expression">Expression as a string.</param>
    /// <returns>Returns the root node of the initialized tree.</returns>
    private Node? InitializeTreeHelper(string expression)
    {
        try
        {
            int i = 0;
            Stack<Node> stack = new Stack<Node>();
            while (i < expression.Length)
            {
                if (expression[i] == ' ')
                {
                    i++;
                }

                if (this.IsNumber(expression[i]))
                {
                    StringBuilder sb = new StringBuilder();
                    while (i < expression.Length && expression[i] != ' ')
                    {
                        sb.Append(expression[i]);
                        i++;
                    }

                    double d;
                    if (!double.TryParse(sb.ToString(), out d))
                    {
                        throw new Exception("Invalid constant.");
                    }

                    var newConstant = new ConstantNode(Convert.ToDouble(sb.ToString()));
                    stack.Push(newConstant);
                }
                else if (this.IsLetter(expression[i]))
                {
                    StringBuilder sb = new StringBuilder();
                    while (i < expression.Length && expression[i] != ' ')
                    {
                        sb.Append(expression[i]);
                        i++;
                    }

                    string newVariableName = sb.ToString();
                    var newVariable = new VariableNode(this.Variables, newVariableName);
                    stack.Push(newVariable);
                }
                else
                {
                    if (stack.Count < 2)
                    {
                        throw new Exception("Mismatched Operators");
                    }

                    Node tempRight = stack.Pop();
                    Node tempLeft = stack.Pop();
                    OperatorNode opNode = this.nodeFactory.CreateOperatorNode(expression[i]);
                    opNode.Left = tempLeft;
                    opNode.Right = tempRight;
                    stack.Push(opNode);
                    i++;
                }
            }

            if (stack.Count == 0)
            {
                return null;
            }

            return stack.Pop();
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Recursively traverses the expression tree to collect the names of all variable nodes into the specified list.
    /// </summary>
    /// <remarks>Variable names are added only once to the list, even if they appear multiple times in the
    /// tree. Constant nodes are ignored during traversal.</remarks>
    /// <param name="list">The list to which unique variable names found in the tree will be added. Must not be null.</param>
    /// <param name="tempRoot">The root node of the subtree to traverse. If null, the method returns immediately.</param>
    private void GetVariableNamesHelper(List<string> list, Node tempRoot)
    {
        if (tempRoot == null || tempRoot is ConstantNode)
        {
            return;
        }

        if (tempRoot is VariableNode)
        {
            var varName = (tempRoot as VariableNode).VariableName;
            if (!list.Contains(varName))
            {
                list.Add(varName);
            }
        }

        if (tempRoot is OperatorNode)
        {
            this.GetVariableNamesHelper(list, (tempRoot as OperatorNode).Left);
            this.GetVariableNamesHelper(list, (tempRoot as OperatorNode).Right);
        }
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
}