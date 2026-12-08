using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ICommand = SmartHomeAutomation.Interfaces.ICommand;
namespace SmartHomeAutomation.Groups

{
    public class Scene
    {
        public string Name { get;private set; }
        private List<ICommand> commands;
        public Scene(string  name)
        {
            Name = name;
            commands = new List<ICommand>();
        }

        public void addCommand(ICommand command)
        {
            commands.Add(command);
        }
        public void Execute()
        {
            Console.WriteLine("=== Executing scene: "+Name+" ===");
            foreach (ICommand c in commands)
                c.Execute();
        }
    }
}
