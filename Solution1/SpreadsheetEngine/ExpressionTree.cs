// <copyright file="ExpressionTree.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text;

namespace SpreadsheetEngine;

public class ExpressionTree
{
    public string ExpressionString
    {
        get;
        set;
    }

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

        public int OperatorPrecedence()
        {
            if (Operator == '*' || Operator == '/')
            {
                return 2;
            }
            else if (Operator == '+' || Operator == '-')
            {
                return 1;
            }

            return 0;
        }
    }
    
    private Node _root;

    public Dictionary<string, double> variables { get; set; }
    
    public ExpressionTree(string expression)
    {
        ExpressionString = expression;
        _root = InitializeTree(expression);
        //InitializeTree(expression);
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

    private Node InitializeTree(string expression)
    {
        int i = 0;
        Node root = null;
        while (i < expression.Length)
        {
            if (IsNumber(expression[i]))
            {
                StringBuilder sb = new StringBuilder();
                while (i < expression.Length && IsNumber(expression[i]))
                {
                    sb.Append(expression[i]);
                    i++;
                }
                var newConstant = new ConstantNode();
                newConstant.Value = Convert.ToDouble(sb.ToString());
                if (root == null)
                {
                    root = newConstant;
                }
                else
                {
                    if (root is OperatorNode opNode)
                    {
                        ((OperatorNode)root).Right = newConstant; // will throw exception if not operator
                    }
                }
            }
            else if (IsLetter(expression[i]))
            {
                StringBuilder sb = new StringBuilder();
                while (i < expression.Length && !IsOperator(expression[i]))
                {
                    sb.Append(expression[i]);
                    i++;
                }
                var newVariable = new VariableNode();
                newVariable.VariableName = sb.ToString();
                if (root == null)
                {
                    root = newVariable;
                }
                else
                {
                    if (root is OperatorNode opNode)
                    {
                        ((OperatorNode)root).Right = newVariable; // will throw exception if not operator
                    }
                }
            }
            else
            {
                OperatorNode opNode = new OperatorNode(expression[i]);
                opNode.Left = root;
                root = opNode;
                i++;
            }

        }
        return root;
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
            if (tempRoot == null)
            {
                tempRoot = newVariable;
            }
            else if (tempRoot is OperatorNode opNode)
            {
                opNode.Right = newVariable;
            }
            
            return RecursiveInitializeTree(expression.Substring(i), tempRoot);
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
            if (tempRoot == null)
            {
                tempRoot = newVariable;
            }
            else if (tempRoot is OperatorNode opNode)
            {
                opNode.Right = newVariable;
            }
            return RecursiveInitializeTree(expression.Substring(i), tempRoot);
        }
        
        // therefore here deal with operator
        if (tempRoot is OperatorNode opRoot)
        {
            var newOp = new OperatorNode(expression[0]);
            newOp.Left = tempRoot;
            newOp.Right = RecursiveInitializeTree(expression.Substring(1), null);
            return newOp;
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