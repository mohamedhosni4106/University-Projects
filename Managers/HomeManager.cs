using SmartHomeAutomation.Commands;
using SmartHomeAutomation.Devices;
using SmartHomeAutomation.Groups;
using SmartHomeAutomation.Interfaces;
using SmartHomeAutomation.Models;
using SmartHomeAutomation.Policies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Managers
{
    internal class HomeManager
    {
        private static HomeManager instance;
        public static HomeManager Instance
        {
            get
            {
                if(instance == null) 
                    instance = new HomeManager();
                return instance;
            }
        }
        public List<User> Users {  get;private set; }
        public List<ISmartDevice>  Devices { get; private set; }
        public List<IDeviseGroup> Groups { get; private set; }
        public List<Scene>Scenes { get; private set; }
        public List <AutomationRule>Rules { get; private set; }
        public CommandHistory History { get; private set; }
        public IEnergyPolicy EnergyPolicy { get; set; }
        private HomeManager()
        {
            Users = new List<User>();
            Devices = new List<ISmartDevice>();
            Groups = new List<IDeviseGroup>();
            Scenes = new List<Scene>();
            Rules = new List<AutomationRule>();
            History= new CommandHistory();
            EnergyPolicy = new ComfortPolicy();
        }

        public ISmartDevice FindDevice(string id)
        {
            foreach (ISmartDevice d  in Devices)
                if (d.Id == id)
                    return d;
            return null;
        }
        public IDeviseGroup FindGroup(string name)
        {
            foreach(IDeviseGroup g in Groups)
                if (g.Name == name) return g;
            return null;
        }
        public Sensor FindSensor(string id)
        {

            foreach (ISmartDevice d in Devices)
            {
                Sensor s = d as Sensor;
                if (s != null && s.Id == id)
                    return s;
            }
            return null;
        }
        public void PrintEnergyReport()
        {
            Console.WriteLine("=== Energy Report ===");
            Console.WriteLine("Policy: "+EnergyPolicy.Name + " ("+EnergyPolicy.GetDescription()+")");
            double totalActive = 0;
            foreach (ISmartDevice d in Devices)
                if (d.IsOn)
                    totalActive += d.PowerConsumption;
            double estimated = totalActive*EnergyPolicy.GetConsumptionMultiplier();
            Console.WriteLine("Estimated (with policy): "+estimated + " W");
        }
             
    }
}
