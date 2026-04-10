// <copyright file="ICommand.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Command interface for implementing the command pattern, which encapsulates an action as an object,
    /// allowing for parameterization of clients with queues, requests, and operations.
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Executes the command, performing the action encapsulated by this command object. This method is responsible for
        /// triggering the changes associated with the command, such as modifying cell properties or updating the spreadsheet state,
        /// and notifying any observers of the changes.
        /// </summary>
        public void Execute();

        /// <summary>
        /// Undoes the command, reverting any changes made by the Execute method and restoring the previous state. This method allows for
        /// implementing undo functionality in applications that support reversible actions, such as spreadsheet editors or text processors.
        /// </summary>
        public void Undo();

        /// <summary>
        /// Description of the command, which provides a human-readable summary of the action performed by this command. This property is useful for
        /// displaying in user interfaces, logging, or debugging purposes.
        /// </summary>
        public string Description { get; }
    }
}
