using System;
using System.Collections.Generic;
using System.Text;

namespace SpreadsheetEngine
{
    public interface ICommand
    {
        public void Execute();

        public void Undo();

        public string Description { get; }
    }
}
