// <copyright file="ChangeCellTextCommand.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Command to change text of cell. This class implements the ICommand interface and encapsulates the action of changing a cell's text,
    /// providing the ability to execute and undo the change.
    /// </summary>
    public class ChangeCellTextCommand : ICommand
    {
        /// <summary>
        /// Cell to be changed.
        /// </summary>
        private Cell cell;

        /// <summary>
        /// Old text saved for undo operation. This field stores the original text of the cell before any changes are made,
        /// allowing the command to revert to this value if an undo operation is performed.
        /// </summary>
        private string oldText;

        /// <summary>
        /// New text saved for execute operation. This field holds the new text that will be applied to the cell when the command is executed,
        /// allowing the command to apply this value during the Execute method.
        /// </summary>
        private string newText;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeCellTextCommand"/> class.
        /// </summary>
        /// <param name="cell">The Cell whose text is to be changed.</param>
        /// <param name="newText">The new text to apply to the cell.</param>
        public ChangeCellTextCommand(Cell cell, string newText)
        {
            this.cell = cell;
            this.oldText = cell.Text;
            this.newText = newText;
        }

        /// <summary>
        /// Gets description of the command, which includes the cell's location and the old and new text involved in the change.
        /// </summary>
        public string Description => $"Change cell ({this.cell.RowIndex}, {this.cell.ColumnIndex}) text from '{this.oldText}' to '{this.newText}'";

        /// <summary>
        /// Executes command - changes the cell's text to the new text specified during command initialization.
        /// This method updates the cell's Text property, which may trigger any associated property change
        /// notifications or updates to dependent cells if the new text represents an expression.
        /// </summary>
        public void Execute() => this.cell.Text = this.newText;

        /// <summary>
        /// Undos command - reverts the cell's text back to the old text that was saved during command initialization,
        /// effectively undoing the change made by the Execute method.
        /// </summary>
        public void Undo() => this.cell.Text = this.oldText;
    }
}
