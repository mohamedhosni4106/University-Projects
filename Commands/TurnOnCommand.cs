using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ICommand = SmartHomeAutomation.Interfaces.ICommand;

namespace SmartHomeAutomation.Commands
{
    public class TurnOnCommand : ICommand
    {
        private ISmartDevice device;
        private bool wasOnBefore;
        public string Description { get { return "Turn ON "+device.Name;}  }
        public TurnOnCommand(ISmartDevice device)
        {
            this.device = device;
        }
        public void Execute()
        {
            wasOnBefore = device.IsOn;
            device.TurnOn();
        }
        public void Undo()
        {
            if(!wasOnBefore)
            {
                device.TurnOff();
            }
        }

    }
}
