using System;
using System.Collections.Generic;
using System.Text;

namespace SpreadsheetEngine
{
    public class ChangeCellColorCommand : ICommand
    {
        private Cell cell;

        private uint oldColor;

        private uint newColor;

        public ChangeCellColorCommand(Cell cell, uint newColor)
        {
            this.cell = cell;
            this.oldColor = cell.BGColor;
            this.newColor = newColor;
        }

        public void Execute() => this.cell.BGColor = this.newColor;

        public void Undo() => this.cell.BGColor = this.oldColor;

        public string Description => $"Change cell ({this.cell.RowIndex}, {this.cell.ColumnIndex}) color from {this.oldColor} to {this.newColor}";
    }
}
