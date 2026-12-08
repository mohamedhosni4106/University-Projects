using SmartHome;
using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Devices
{
    public class Thermostat:ISmartDevice
    {
        public string Id { get;private set; }
        public string Name { get;private set; }
        public bool IsOn { get; private set; }
        public DeviceStatus Status { get; set; }
        public double PowerConsumption { get;private set; }
        public double TargetTemperature { get; set; }
        public double CurrentTemperature { get; set; }
        public Thermostat(string id , string name)
        {
            Id = id;
            Name = name;
            IsOn = false;
            Status = DeviceStatus.Connected;
            PowerConsumption = 1500;
            TargetTemperature = 22;
            CurrentTemperature = 20;
        }

        public void TurnOn()
        {
            IsOn = true;
            Console.WriteLine("-> Thermostat ["+Name+"] turned ON");
        }
        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("-> Thermostat ["+Name+"] turned OFF");
        }
        public string GetStatus()
        {
            string state = IsOn ? "ON" : "OFF";
            return "[Thermostat]" + Name + " | " + state + 
                " | Target: " + TargetTemperature + "C";
        }
    }
}
