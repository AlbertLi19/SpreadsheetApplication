// <copyright file="OperatorNodeFactory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// Factory class to create OperatorNode subclasses.
/// </summary>
internal class OperatorNodeFactory
{
    /// <summary>
    /// Creates an operator node.
    /// </summary>
    /// <param name="c">Type of operator as char.</param>
    /// <param name="left">Left subtree.</param>
    /// <param name="right">Right subtree.</param>
    /// <returns>Inputted operator represented by OperatorNode.</returns>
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

    /// <summary>
    /// Operator Node for addition.
    /// </summary>
    private class AddOperatorNode : OperatorNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddOperatorNode"/> class.
        /// </summary>
        /// <param name="left">Left subtree.</param>
        /// <param name="right">Right subtree.</param>
        internal AddOperatorNode(Node left, Node right)
        {
            this.Left = left;
            this.Right = right;
        }

        /// <summary>
        /// Gets value of left subtree added with right subtree.
        /// </summary>
        /// <exception>Throws exception if left or right subtree are null.</exception>
        /// <returns>Left subtree plus right subtree as double.</returns>
        public override double Evaluate()
        {
            return this.Left.Evaluate() + this.Right.Evaluate();
        }
    }

    private class SubtractOperatorNode : OperatorNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SubtractOperatorNode"/> class.
        /// </summary>
        /// <param name="left">Left subtree.</param>
        /// <param name="right">Right subtree.</param>
        internal SubtractOperatorNode(Node left, Node right)
        {
            this.Left = left;
            this.Right = right;
        }

        /// <summary>
        /// Gets value of left subtree subtracted with right subtree.
        /// </summary>
        /// <exception>Throws exception if left or right subtree are null.</exception>
        /// <returns>Left subtree minus right subtree as double.</returns>
        public override double Evaluate()
        {
            return this.Left.Evaluate() - this.Right.Evaluate();
        }
    }

    private class MultiplyOperatorNode : OperatorNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultiplyOperatorNode"/> class.
        /// </summary>
        /// <param name="left">Left subtree.</param>
        /// <param name="right">Right subtree.</param>
        internal MultiplyOperatorNode(Node left, Node right)
        {
            this.Left = left;
            this.Right = right;
        }

        /// <summary>
        /// Gets value of left subtree multiplied with right subtree.
        /// </summary>
        /// <exception>Throws exception if left or right subtree are null.</exception>
        /// <returns>Left subtree times right subtree as double.</returns>
        public override double Evaluate()
        {
            return this.Left.Evaluate() * this.Right.Evaluate();
        }
    }

    private class DivideOperatorNode : OperatorNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DivideOperatorNode"/> class.
        /// </summary>
        /// <param name="left">Left subtree.</param>
        /// <param name="right">Right subtree.</param>
        internal DivideOperatorNode(Node left, Node right)
        {
            this.Left = left;
            this.Right = right;
        }

        /// <summary>
        /// Gets value of left subtree divided by right subtree.
        /// </summary>
        /// <exception>Throws exception if left or right subtree are null.</exception>
        /// <returns>Left subtree over right subtree as double.</returns>
        public override double Evaluate()
        {
            return this.Left.Evaluate() / this.Right.Evaluate();
        }
    }
}