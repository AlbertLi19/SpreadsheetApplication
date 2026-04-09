using System;
using System.Collections.Generic;
using System.Text;

namespace SpreadsheetEngine
{
    public class CompositeCommand : ICommand
    {
        private List<ICommand> commands;

        public CompositeCommand(IEnumerable<ICommand> commands)
        {
            this.commands = new List<ICommand>(commands);
        }

        public void Execute()
        {
            foreach (ICommand command in this.commands)
            {
                command.Execute();
            }
        }

        public void Undo()
        {
            for (int i = this.commands.Count - 1; i >= 0; i--)
            {
                this.commands[i].Undo();
            }
        }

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
    }
}
