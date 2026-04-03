// <copyright file="OperatorNodeFactory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Numerics;
using System.Reflection;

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
    internal OperatorNode CreateOperatorNode(char c)
    {
        object operatorNodeObject = System.Activator.CreateInstance(operators[c]);
        if (operatorNodeObject is OperatorNode)
        {
            return (OperatorNode)operatorNodeObject;
        }
        throw new Exception("OperatorNodeFactory failed to create operator node.");
    }

    private Dictionary<char, Type> operators = new Dictionary<char, Type>();

    private delegate void OnOperator(char op, Type type);

    private void TraverseAvailableOperators(OnOperator onOperator)
    {
        Type operatorNodeType = typeof(OperatorNode);
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            IEnumerable<Type> operatorTypes = assembly.GetTypes().Where(type => type.IsSubclassOf(operatorNodeType));
            foreach (var type in operatorTypes)
            {
                PropertyInfo operatorField = type.GetProperty("Operator", BindingFlags.NonPublic|BindingFlags.Static);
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

        internal static char Operator
        {
            get { return '+'; }
        }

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

        internal static char Operator
        {
            get { return '-'; }
        }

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

        internal static char Operator
        {
            get { return '*'; }
        }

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

        internal static char Operator
        {
            get { return '/'; }
        }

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
    internal OperatorNodeFactory()
    {
        TraverseAvailableOperators((op, type) => operators.Add(op, type));
    }
}