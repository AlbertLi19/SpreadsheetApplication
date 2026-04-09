using System;
using System.Collections.Generic;
using System.Text;

namespace SpreadsheetEngine
{
    public class ChangeCellTextCommand : ICommand
    {
        private Cell cell;

        private string oldText;

        private string newText;

        public ChangeCellTextCommand(Cell cell, string newText)
        {
            this.cell = cell;
            this.oldText = cell.Text;
            this.newText = newText;
        }

        public void Execute() => this.cell.Text = this.newText;

        public void Undo() => this.cell.Text = this.oldText;

        public string Description => $"Change cell ({this.cell.RowIndex}, {this.cell.ColumnIndex}) text from '{this.oldText}' to '{this.newText}'";
    }
}
