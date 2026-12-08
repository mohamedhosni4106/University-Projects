using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Interfaces
{
    public interface IDeviseGroup
    {
        string Name { get; }
        void AddDevice(ISmartDevice device);
        void AddGroup(IDeviseGroup group);
        List<ISmartDevice> GetAllDevices();
        void TurnAllOn();
        void TurnAllOff();
        void PrintStructure(string indent);
    }
}
