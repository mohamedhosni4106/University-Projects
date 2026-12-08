using SmartHome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Interfaces
{
    public interface ISmartDevice
    {
        string Id { get; }
        string Name { get; }
        bool IsOn {  get; }
        DeviceStatus Status { get; set; }
        double PowerConsumption { get;}

        void TurnOn();
        void TurnOff();
        string GetStatus();

    }
}
