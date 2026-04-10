// <copyright file="CompositeCommand.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Composite command that executes multiple commands together.
    /// This class implements the ICommand interface and allows for grouping multiple commands into a single composite command,
    /// enabling batch execution and undo operations.
    /// </summary>
    public class CompositeCommand : ICommand
    {
        /// <summary>
        /// List of commands that are part of this composite command.
        /// Each command in this list will be executed in sequence when the Execute method is called,
        /// and undone in reverse order when the Undo method is called, allowing for coordinated operations across multiple commands.
        /// </summary>
        private List<ICommand> commands;

        /// <summary>
        /// Initializes a new instance of the <see cref="CompositeCommand"/> class.
        /// </summary>
        /// <param name="commands">List of commands to be included in the composite command.</param>
        public CompositeCommand(IEnumerable<ICommand> commands)
        {
            this.commands = new List<ICommand>(commands);
        }

        /// <summary>
        /// Gets a description of the composite command, which includes the descriptions of all individual commands contained within it.
        /// </summary>
        public string Description
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Composite Command:");
                foreach (ICommand command in this.commands)
                {
                    sb.AppendLine($"  - {command.Description}");
                }

                return sb.ToString();
            }
        }

        /// <summary>
        /// Executes the composite command by calling the Execute method of each individual command in sequence.
        /// </summary>
        public void Execute()
        {
            foreach (ICommand command in this.commands)
            {
                command.Execute();
            }
        }

        /// <summary>
        /// Undos the composite command by calling the Undo method of each individual command in reverse order.
        /// </summary>
        public void Undo()
        {
            for (int i = this.commands.Count - 1; i >= 0; i--)
            {
                this.commands[i].Undo();
            }
        }
    }
}
