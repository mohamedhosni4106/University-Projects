using SmartHome;
using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Devices
{
    public class Sensor:ISmartDevice,ISubject
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public bool IsOn { get; private set; }
        public DeviceStatus Status { get; set; }
        public double PowerConsumption { get; private set; }
        public double Reading {  get; private set; }
        public string Unit {  get; private set; }
        public List<IObserver> observers;
        public Sensor(string id,string name, string unit)
        {
            Id = id;
            Name = name;
            Unit = unit;
            IsOn = true;
            Status = DeviceStatus.Connected;
            PowerConsumption = 1;
            Reading = 0;
            observers = new List<IObserver>();
        }

        public void TurnOn()
        {
            IsOn = true;
        }
        public void TurnOff() { IsOn = false; }
        public string GetStatus()
        {
            return "[Sensor] " + Name + " | Reading: " + Reading + " " + Unit;
        }
        public void SetReading(double value)
        {
            Reading = value;
            NotifyObservers();
        }
        public void Subscribe(IObserver observer)
        {
            observers.Add(observer);
        }
        public void Unsubscribe(IObserver observer)
        {
            List<IObserver>newList= new List<IObserver>();
            foreach (IObserver o in observers)
            {
                if (o != observer)
                {
                    newList.Add(o);
                }
            }
            observers = newList;
        }
        public void NotifyObservers()
        {
            foreach (IObserver o in observers)
            {
                o.Update(this);
            }
        }
    }
}
