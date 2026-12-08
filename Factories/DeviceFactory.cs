using SmartHome;
using SmartHomeAutomation.Devices;
using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Factories
{
    public static class DeviceFactory
    {
        public static ISmartDevice Create(DeviceType type, string id, string name)
        {
            if (type == DeviceType.Light) { return new Light(id, name); }
            if (type == DeviceType.Thermostat) { return new Thermostat(id, name); }
            if (type == DeviceType.PowerPlug) { return new PowerPlug(id, name); }
            if (type == DeviceType.Sensor) { return new Sensor(id, name,"C"); }
            return null;
        }
    }
}
