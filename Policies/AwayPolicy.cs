using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Policies
{
    internal class AwayPolicy:IEnergyPolicy
    {
        public string Name { get { return "Away"; } }
        public double GetConsumptionMultiplier() { return 0.2; }
        public string GetDescription() { return "Maximum Power, about 80% saving. "; }
    }
}
