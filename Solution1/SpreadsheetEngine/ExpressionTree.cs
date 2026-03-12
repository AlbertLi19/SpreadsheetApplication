// <copyright file="ExpressionTree.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text;

namespace SpreadsheetEngine;

public class ExpressionTree
{
    private abstract class Node
    {

    }

    private class ConstantNode : Node
    {
        public double Value { get; set; }
    }

    private class VariableNode : Node
    {
        public string VariableName { get; set; }
    }

    private class OperatorNode : Node
    {
        public OperatorNode(char c)
        {
            Operator = c;
            Left = Right = null;
        }
            
        public char Operator { get; set; }

        public Node Left { get; set; }
        public Node Right { get; set; }
    }
    
    private Node _root;

    public Dictionary<string, double> variables { get; set; }
    
    public ExpressionTree(string expression)
    {
        _root = RecursiveInitializeTree(expression, null);
        variables = new Dictionary<string, double>();
    }

    public void SetVariable(string variableName, double variableValue)
    {
        if (!variables.ContainsKey(variableName))
        {
            variables.Add(variableName, variableValue);
        }
    }

    public double Evaluate()
    {
        return RecursiveEvaluate(_root);
    }

    private double RecursiveEvaluate(Node tempRoot)
    {
        if (tempRoot == null)
        {
            return 0;
        }

        if (tempRoot is OperatorNode opNode) // so has two children
        {
            double leftVal = RecursiveEvaluate(opNode.Left);
            double rightVal = RecursiveEvaluate(opNode.Right);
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
            if (variables.ContainsKey(varName))
            {
                return variables[varName];
            }
            else
            {
                //throw new KeyNotFoundException();
            }
        } 
        else if (tempRoot is ConstantNode constNode)
        {
            return constNode.Value;
        }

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
            while (i < expression.Length && (IsNumber(expression[i]) || expression[i] == '.'))
            {
                sb.Append(expression[i]);
                i++;
            }

            var newVariable = new ConstantNode();
            newVariable.Value = Convert.ToDouble(sb.ToString());
            return RecursiveInitializeTree(expression.Substring(i), newVariable);
        }

        // if new variable to be added
        if (IsLetter(expression[0]))
        {
            StringBuilder sb = new StringBuilder();
            int i = 0;
            while (i < expression.Length && !IsOperator(expression[i]))
            {
                sb.Append(expression[i]);
                i++;
            }
            var newVariable = new VariableNode();
            newVariable.VariableName = sb.ToString();
            return RecursiveInitializeTree(expression.Substring(i), newVariable);
        }
        
        // if multiplication/division operator
        if (expression[0] == '*' || expression[0] == '/')
        {
            var newOperator = new OperatorNode(expression[0]);
            if (tempRoot is OperatorNode opNode)
            {
                newOperator.Left = opNode.Right;
                newOperator.Right = RecursiveInitializeTree(expression.Substring(1), null);
                opNode.Right = newOperator;
                return tempRoot;
            }
            
            // else no prior operation, root is a value
            newOperator.Left = tempRoot;
            newOperator.Right = RecursiveInitializeTree(expression.Substring(1), null);
            return newOperator;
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