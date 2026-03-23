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
    
        internal AddOperatorNode()
        {
        }
    }

    internal OperatorNode CreateOperatorNode(char c)
    {
        if (c == '+')
        {
            return new AddOperatorNode();
        }

        if (c == '-')
        {
            return new SubtractOperatorNode();
        }

        if (c == '*')
        {
            return new MultiplyOperatorNode();
        }

        if (c == '/')
        {
            return new DivideOperatorNode();
        }

        return null;
    }
    
    internal class SubtractOperatorNode : OperatorNode
    {
        public override double Evaluate()
        {
            return this.Left.Evaluate() - this.Right.Evaluate();
        }
    
        internal SubtractOperatorNode()
        {
        }
    }
    
    internal class MultiplyOperatorNode : OperatorNode
    {
        public override double Evaluate()
        {
            return this.Left.Evaluate() * this.Right.Evaluate();
        }
    
        internal MultiplyOperatorNode()
        {
        }
    }
    
    internal class DivideOperatorNode : OperatorNode
    {
        public override double Evaluate()
        {
            return this.Left.Evaluate() / this.Right.Evaluate();
        }
    
        internal DivideOperatorNode()
        {
        }
    }
    
    
}