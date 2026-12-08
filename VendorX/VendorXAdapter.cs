using SmartHome;
using SmartHomeAutomation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.VendorX
{
    public class VendorXAdapter:ISmartDevice
    {
        private VendorXDevice vendorDevise;
        public string Id {get{   return vendorDevise.DeviceId; }}
        public string Name { get  { return vendorDevise.DeviceName; } }
        public bool IsOn { get{return vendorDevise.PowerState;}}
        public DeviceStatus Status { get; set; }
        public double PowerConsumption {  get;private set; }

        public VendorXAdapter(VendorXDevice device)
        {
            vendorDevise = device;
            Status = DeviceStatus.Connected;
            PowerConsumption = 60;
        }
        public void TurnOn()
        {
            vendorDevise.Activate();
            Console.WriteLine("[Adapter] VendorX ["+Name+"] ON");
        }
        public void TurnOff()
        {
            vendorDevise.Deactivate();
            Console.WriteLine("[Adapter] vendorX ["+Name+"] OFF");
        }
        public string GetStatus()
        {
            return "[Adapter-VendorX] " + vendorDevise.ReadVendorState();
        }
    }
}
