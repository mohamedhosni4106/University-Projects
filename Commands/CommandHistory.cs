using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ICommand = SmartHomeAutomation.Interfaces.ICommand;

namespace SmartHomeAutomation.Commands
{
    public class CommandHistory
    {
        private List<ICommand> history;
        public CommandHistory()
        {
            history = new List<ICommand>();
        }
        public void ExecuteCommand(ICommand cmd)
        {
            cmd.Execute();
            history.Add(cmd);
        }
        public void UndoLast()
        {
            if (history.Count == 0) { Console.WriteLine("no command to undo"); return; } 
            ICommand last = history[history.Count - 1];
            Console.WriteLine("undoing: "+last.Description);
            last.Undo();
            history.RemoveAt(history.Count - 1);
        }
        public void PrintHistory()
        {
            if (history.Count == 0) { Console.WriteLine("history is empty ."); return; }
            Console.WriteLine("Command History ---");
            for (int i = 0; i < history.Count; i++)
            {
                Console.WriteLine(" " + i + 1 + ". " + history[i].Description);
            }
        }
    }
}
