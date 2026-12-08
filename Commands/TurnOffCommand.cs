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
    public class TurnOffCommand : ICommand
    {
        private ISmartDevice device;
        private bool wasOnBefore;
        public string Description { get { return "Turn OFF "+device.Name;}  }
        public TurnOffCommand(ISmartDevice device)
        {
            this.device = device;
        }
        public void Execute()
        {
            wasOnBefore = device.IsOn;
            device.TurnOff();
        }
        public void Undo()
        {
            if (wasOnBefore) { device.TurnOn(); }
        }
    }
}
