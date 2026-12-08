using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Policies
{
    public class ComfortPolicy:IEnergyPolicy
    {
        public string Name { get { return "Comfort"; } }
        public double GetConsumptionMultiplier() { return 1.0; }
        public string GetDescription() { return "Maximum comfort, no saving. "; }
    }
}
