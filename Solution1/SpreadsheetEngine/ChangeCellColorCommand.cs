// <copyright file="ChangeCellColorCommand.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Command to change color of cell.
    /// </summary>
    public class ChangeCellColorCommand : ICommand
    {
        /// <summary>
        /// Cell to be changed.
        /// </summary>
        private Cell cell;

        /// <summary>
        /// Old color saved for undo operation.
        /// </summary>
        private uint oldColor;

        /// <summary>
        /// New color saved for execute operation.
        /// </summary>
        private uint newColor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeCellColorCommand"/> class.
        /// </summary>
        /// <param name="cell">The cell whose color is to be changed.</param>
        /// <param name="newColor">The new color to apply to the cell.</param>
        public ChangeCellColorCommand(Cell cell, uint newColor)
        {
            this.cell = cell;
            this.oldColor = cell.BGColor;
            this.newColor = newColor;
        }

        /// <summary>
        /// Gets description of the command, which includes the cell's location and the old and new colors involved in the change.
        /// </summary>
        public string Description => $"Change cell ({this.cell.RowIndex}, {this.cell.ColumnIndex}) color from {this.oldColor} to {this.newColor}";

        /// <summary>
        /// Executes command - changes the cell's background color to the new color specified during command initialization.
        /// </summary>
        public void Execute() => this.cell.BGColor = this.newColor;

        /// <summary>
        /// Undos command - reverts the cell's background color back to the old color that was saved during command initialization,
        /// effectively undoing the change made by the Execute method.
        /// </summary>
        public void Undo() => this.cell.BGColor = this.oldColor;
    }
}
