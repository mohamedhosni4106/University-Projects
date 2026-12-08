using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Models
{
    public class AutomationRule
    {
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public string SensorId { get; set; }
        public double Threshold { get; set; }
        public ISmartDevice TargetDevice { get; set; }
        public bool TurnOnWhenAbove {get;set;}
        private List<string> executionLog;
        public AutomationRule(string name)
        {
            Name = name;
            IsEnabled = true;
            executionLog = new List<string>();
        }
        public void Evaluate(double currentReading)
        {
            if (!IsEnabled || TargetDevice == null) return;
            bool conditionMet;

            if (TurnOnWhenAbove) conditionMet = currentReading > Threshold;
            else conditionMet = currentReading < Threshold;

            if (!conditionMet) return;

            if (TurnOnWhenAbove && !TargetDevice.IsOn)
            {
                TargetDevice.TurnOn();
                Log("Turned On " + TargetDevice.Name + " (reading = " + currentReading + " )");
            }
        }

        private void Log(string message)
        {
            string entry = DateTime.Now.ToString("HH:mm:ss") + " - " +message;
            Console.WriteLine("[Rule "+Name  +" ] "+ entry);
        }

        public void PrintLog()
        {
            Console.WriteLine("--- Log for Rule: " + Name + " ---");
            if (executionLog.Count == 0)
            {
                Console.WriteLine("(empty)");
                return;
            }
            foreach (string entry in executionLog)
            {
                Console.WriteLine(" "+entry);
            }
        }
    }
}
