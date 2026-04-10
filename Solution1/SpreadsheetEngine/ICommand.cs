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
        /// Gets a description of the command, which provides a human-readable summary of the action that the command represents.
        /// This description can be used for logging, debugging, or displaying information about the command in user interfaces,
        /// such as undo/redo menus or command history lists.
        /// </summary>
        public string Description { get; }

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
    }
}
