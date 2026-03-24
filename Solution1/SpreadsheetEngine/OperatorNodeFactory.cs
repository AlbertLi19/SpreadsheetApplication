// <copyright file="OperatorNodeFactory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

internal class OperatorNodeFactory
{
    internal class AddOperatorNode : OperatorNode
    {
        public override double Evaluate()
        {
            return this.Left.Evaluate() + this.Right.Evaluate();
        }
    
        internal AddOperatorNode(Node left, Node right)
        {
            this.Left = left;
            this.Right = right;
        }
    }

    internal OperatorNode CreateOperatorNode(char c, Node left, Node right)
    {
        if (c == '+')
        {
            return new AddOperatorNode(left, right);
        }

        if (c == '-')
        {
            return new SubtractOperatorNode(left, right);
        }

        if (c == '*')
        {
            return new MultiplyOperatorNode(left, right);
        }

        if (c == '/')
        {
            return new DivideOperatorNode(left, right);
        }

        return null;
    }
    
    internal class SubtractOperatorNode : OperatorNode
    {
        public override double Evaluate()
        {
            return this.Left.Evaluate() - this.Right.Evaluate();
        }
    
        internal SubtractOperatorNode(Node left, Node right)
        {
            this.Left = left;
            this.Right = right;
        }
    }
    
    internal class MultiplyOperatorNode : OperatorNode
    {
        public override double Evaluate()
        {
            return this.Left.Evaluate() * this.Right.Evaluate();
        }
    
        internal MultiplyOperatorNode(Node left, Node right)
        {
            this.Left = left;
            this.Right = right;
        }
    }
    
    internal class DivideOperatorNode : OperatorNode
    {
        public override double Evaluate()
        {
            return this.Left.Evaluate() / this.Right.Evaluate();
        }
    
        internal DivideOperatorNode(Node left, Node right)
        {
            this.Left = left;
            this.Right = right;
        }
    }
    
    
}