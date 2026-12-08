using SmartHomeAutomation.Devices;
using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Observers
{
    public class Dashboard:IObserver
    {
        public string Name {  get;private set; }
        public Dashboard(string name)
        {
            Name=name;
        }
        public void Update(ISubject subject)
        {
            Sensor sensor = subject as Sensor;
            if (sensor == null)
                return;
            Console.WriteLine("[Dashboard "+Name+"] Update: "
                +sensor.Name+" ="+sensor.Reading+" "+sensor.Unit);
        }
    }
}
