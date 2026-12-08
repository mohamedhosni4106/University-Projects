using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Groups
{
    public class DeviceGroup:IDeviseGroup
    {
        public string Name { get;private set; }
        private List<ISmartDevice> devices;
        private List<IDeviseGroup> groups;
        public DeviceGroup(string name)
        {
            Name = name;
            devices = new List<ISmartDevice>();
            groups = new List<IDeviseGroup>();
        }
        public void AddDevice(ISmartDevice device)
        {
            devices.Add(device);
        }
        public void AddGroup(IDeviseGroup group)
        {
            groups.Add(group);
        }
        public List<ISmartDevice> GetAllDevices()
        {
            List<ISmartDevice> All = new List<ISmartDevice>();
            foreach (ISmartDevice d in devices)
                All.Add(d);
            foreach (IDeviseGroup g in groups)
            {
                List<ISmartDevice> sub = g.GetAllDevices();
                foreach (ISmartDevice d in sub)
                    All.Add(d);
            }

            return All;

        }
        public void TurnAllOn()
        {
            Console.WriteLine("[Room " + Name + "] Turning All devices ON:");
            foreach (ISmartDevice d in GetAllDevices())
                d.TurnOn();
        }
        public void TurnAllOff()
        {
            Console.WriteLine("{Group " + Name + "] Turning all devices OFF:");
            foreach (ISmartDevice d in GetAllDevices())
                d.TurnOff();
        }

        public void PrintStructure(string indent)
        {
            Console.WriteLine(indent + "+Group: " + Name);
            foreach (ISmartDevice d in devices)
            {
                Console.WriteLine(indent + " -" + d.GetStatus());
            }
            foreach (IDeviseGroup g in groups)
            {
                g.PrintStructure(indent + " ");
            }
        }
    }
}
