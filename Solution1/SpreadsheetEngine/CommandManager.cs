// <copyright file="CommandManager.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Manages undo and redo stack.
    /// </summary>
    public class CommandManager
    {
        /// <summary>
        /// Undo stack, stores commands that have been executed and can be undone.
        /// </summary>
        private Stack<ICommand> undoStack = new Stack<ICommand>();

        /// <summary>
        /// Redo stack, stores commands that have been undone and can be redone.
        /// </summary>
        private Stack<ICommand> redoStack = new Stack<ICommand>();

        /// <summary>
        /// Gets a value indicating whether an undo operation can be performed.
        /// </summary>
        public bool CanUndo => this.undoStack.Count > 0;

        /// <summary>
        /// Gets a value indicating whether a redo operation can be performed.
        /// </summary>
        public bool CanRedo => this.redoStack.Count > 0;

        /// <summary>
        /// Executes the specified command and adds it to the undo stack.
        /// </summary>
        /// <remarks>After execution, the command is available for undo operations, and the redo stack is
        /// cleared. This method is typically used to perform user actions that should be undoable.</remarks>
        /// <param name="command">The command to execute. Cannot be null.</param>
        public void Execute(ICommand command)
        {
            command.Execute();
            this.undoStack.Push(command);
            this.redoStack.Clear();
        }

        /// <summary>
        /// Undoes the most recent command, reverting the last operation if possible.
        /// </summary>
        /// <remarks>If there are no commands to undo, an error is reported and no action is taken. After
        /// a successful undo, the command can be redone using the corresponding redo functionality.</remarks>
        public void Undo()
        {
            try
            {
                if (this.CanUndo)
                {
                    ICommand command = this.undoStack.Pop();
                    command.Undo();
                    this.redoStack.Push(command);
                }
                else
                {
                    throw new InvalidOperationException("No commands to undo.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during undo: {ex.Message}");
            }
        }

        /// <summary>
        /// Performs the most recent undone command, restoring the state to what it was before the last undo operation.
        /// </summary>
        /// <remarks>If there are no commands available to redo, the method throws an
        /// InvalidOperationException. After redoing a command, it becomes available for undo again.</remarks>
        public void Redo()
        {
            try
            {
                if (this.CanRedo)
                {
                    ICommand command = this.redoStack.Pop();
                    command.Execute();
                    this.undoStack.Push(command);
                }
                else
                {
                    throw new InvalidOperationException("No commands to redo.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during redo: {ex.Message}");
            }
        }

        /// <summary>
        /// Clears both the undo and redo stacks, effectively resetting the command history and preventing any further
        /// undo or redo operations until new commands are executed. This can be useful in scenarios
        /// where you want to start fresh with a new set of commands or when resetting the state of the application.
        /// </summary>
        public void Clear()
        {
            this.undoStack.Clear();
            this.redoStack.Clear();
        }
    }
}
