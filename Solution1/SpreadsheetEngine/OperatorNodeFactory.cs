// <copyright file="OperatorNodeFactory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

using System.Numerics;
using System.Reflection;

/// <summary>
/// Factory class to create OperatorNode subclasses.
/// </summary>
internal class OperatorNodeFactory
{
    private Dictionary<char, Type> operators = new Dictionary<char, Type>();

    /// <summary>
    /// Initializes a new instance of the <see cref="OperatorNodeFactory"/> class and populates the available operators.
    /// </summary>
    /// <remarks>This constructor scans for available operator types and registers them for later use. It is
    /// intended for internal use within the assembly.</remarks>
    internal OperatorNodeFactory()
    {
        this.TraverseAvailableOperators((op, type) => this.operators.Add(op, type));
    }

    private delegate void OnOperator(char op, Type type);

    /// <summary>
    /// Creates an operator node.
    /// </summary>
    /// <param name="c">Type of operator as char.</param>
    /// <returns>Inputted operator represented by OperatorNode.</returns>
    internal OperatorNode CreateOperatorNode(char c)
    {
        object operatorNodeObject = System.Activator.CreateInstance(this.operators[c]);
        if (operatorNodeObject is OperatorNode)
        {
            return (OperatorNode)operatorNodeObject;
        }

        throw new Exception("OperatorNodeFactory failed to create operator node.");
    }

    private void TraverseAvailableOperators(OnOperator onOperator)
    {
        Type operatorNodeType = typeof(OperatorNode);
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            IEnumerable<Type> operatorTypes = assembly.GetTypes().Where(type => type.IsSubclassOf(operatorNodeType));
            foreach (var type in operatorTypes)
            {
                PropertyInfo operatorField = type.GetProperty("Operator", BindingFlags.NonPublic | BindingFlags.Static);
                if (operatorField != null)
                {
                    object value = operatorField.GetValue(type);
                    if (value is char)
                    {
                        char operatorSymbol = (char)value;
                        onOperator(operatorSymbol, type);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Operator Node for addition.
    /// </summary>
    public class AddOperatorNode : OperatorNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddOperatorNode"/> class.
        /// </summary>
        /// <param name="left">Left subtree.</param>
        /// <param name="right">Right subtree.</param>
        public AddOperatorNode()
        {
            this.Left = null;
            this.Right = null;
        }

        /// <summary>
        /// Gets the operator character used for addition operations.
        /// </summary>
        internal static char Operator
        {
            get { return '+'; }
        }

        /// <summary>
        /// Gets the precedence value used to determine the order of operation evaluation.
        /// </summary>
        internal override int Precedence
        {
            get { return 1; }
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

    /// <summary>
    /// Represents a binary operator node that performs subtraction between two operand nodes in an expression tree.
    /// </summary>
    /// <remarks>This class is typically used as part of an expression tree to model and evaluate arithmetic
    /// expressions involving subtraction. The left and right child nodes represent the operands to be subtracted.
    /// Subtraction is performed as left minus right. This node assumes standard operator precedence for subtraction
    /// when used in expression parsing.</remarks>
    public class SubtractOperatorNode : OperatorNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SubtractOperatorNode"/> class.
        /// </summary>
        /// <param name="left">Left subtree.</param>
        /// <param name="right">Right subtree.</param>
        public SubtractOperatorNode()
        {
            this.Left = null;
            this.Right = null;
        }

        /// <summary>
        /// Gets the operator character represented by this property.
        /// </summary>
        internal static char Operator
        {
            get { return '-'; }
        }

        /// <summary>
        /// Gets the precedence value used to determine the order of operation evaluation.
        /// </summary>
        internal override int Precedence
        {
            get { return 1; }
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

    /// <summary>
    /// Represents a multiplication operator node in an expression tree, evaluating the product of its left and right
    /// subtrees.
    /// </summary>
    public class MultiplyOperatorNode : OperatorNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultiplyOperatorNode"/> class.
        /// </summary>
        /// <param name="left">Left subtree.</param>
        /// <param name="right">Right subtree.</param>
        public MultiplyOperatorNode()
        {
            this.Left = null;
            this.Right = null;
        }

        /// <summary>
        /// Gets the operator character used for multiplication.
        /// </summary>
        internal static char Operator
        {
            get { return '*'; }
        }

        /// <summary>
        /// Gets the operator precedence level for this expression.
        /// </summary>
        internal override int Precedence
        {
            get { return 2; }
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

    /// <summary>
    /// Represents a division operator node in an expression tree that evaluates the result of dividing the left subtree
    /// by the right subtree.
    /// </summary>
    public class DivideOperatorNode : OperatorNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DivideOperatorNode"/> class.
        /// </summary>
        /// <param name="left">Left subtree.</param>
        /// <param name="right">Right subtree.</param>
        public DivideOperatorNode()
        {
            this.Left = null;
            this.Right = null;
        }

        /// <summary>
        /// Gets the operator character represented by this property.
        /// </summary>
        internal static char Operator
        {
            get { return '/'; }
        }

        /// <summary>
        /// Gets the operator precedence value for this expression node.
        /// </summary>
        internal override int Precedence
        {
            get { return 2; }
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