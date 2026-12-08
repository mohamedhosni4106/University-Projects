using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.VendorX
{
    public class VendorXDevice
    {
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public bool PowerState { get; set; }
        public VendorXDevice(string id, string name)
        {
            DeviceId = id;
            DeviceName = name;
            PowerState = false;
        }
        public void Activate() { PowerState = true; }
        public void Deactivate() { PowerState = false; }
        public string ReadVendorState()
        {
            string state = PowerState ? "1" : "0";
            return "VendorX::" + DeviceName + "::" + state;
        }
    }
}
