using System;
using System.Collections.Generic;
using System.Text;

namespace SpreadsheetEngine
{
    public class CommandManager
    {
        private Stack<ICommand> undoStack = new Stack<ICommand>();

        private Stack<ICommand> redoStack = new Stack<ICommand>();

        public bool CanUndo => this.undoStack.Count > 0;

        public bool CanRedo => this.redoStack.Count > 0;

        public void Execute(ICommand command)
        {
            command.Execute();
            this.undoStack.Push(command);
            this.redoStack.Clear();
        }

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
    }
}
