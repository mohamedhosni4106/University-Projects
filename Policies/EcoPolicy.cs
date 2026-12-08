using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Policies
{
    public class EcoPolicy:IEnergyPolicy
    {
        public string Name { get { return "Eco"; } }
        public double GetConsumptionMultiplier() { return 0.6; }
        public string GetDescription() { return "Balanced, about 40% saving . "; }
    }
}
