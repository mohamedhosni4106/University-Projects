using SmartHome;
using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Devices
{
    public class Light : ISmartDevice
    {
        public string Id { get;private set; }
        public string Name { get; private set; }
        public bool IsOn { get; private set; }
        public DeviceStatus Status { get; set; }
        public double PowerConsumption {  get; private set; }
        public Light(string id , string name)
        {
            Id = id;
            Name = name;
            IsOn = false;
            Status = DeviceStatus.Connected;
            PowerConsumption = 10;
        }
        public void TurnOn()
        {
            IsOn = true;
            Console.WriteLine("-> Light ["+ Name + "] turned On");
        }
        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("-> light [" + Name + "] turned OFF");
        }
        public string GetStatus()
        {
            string state = IsOn? "ON" : "OFF";
            return "[Light] " + Name + " | " + state + " | " + Status; 
        }
    }
}
