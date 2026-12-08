using SmartHome;
using SmartHomeAutomation.Commands;
using SmartHomeAutomation.Devices;
using SmartHomeAutomation.Factories;
using SmartHomeAutomation.Groups;
using SmartHomeAutomation.Interfaces;
using SmartHomeAutomation.Managers;
using SmartHomeAutomation.Models;
using SmartHomeAutomation.Observers;
using SmartHomeAutomation.Policies;
using SmartHomeAutomation.VendorX;
using System;
using System.Collections.Generic;

namespace SmartHome
{
    class Program
    {
        static HomeManager hm;
        static void Pretty()
        {
            Console.Title = "Smart Home System";
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("============================================");
            Console.WriteLine("   SMART HOME AUTOMATION SYSTEM");
            Console.WriteLine("============================================");
            Console.ResetColor();
            Console.SetWindowSize(60, 30);
        }

        static void Main(string[] args)
        {
            Pretty();
          

            hm = HomeManager.Instance;
            LoadDemoData();

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("--- MAIN MENU ---");
                Console.WriteLine(" 1) List Users");
                Console.WriteLine(" 2) Add User");
                Console.WriteLine(" 3) List Devices");
                Console.WriteLine(" 4) Add Device (Factory)");
                Console.WriteLine(" 5) Toggle Device ON/OFF");
                Console.WriteLine(" 6) Show Groups (Composite)");
                Console.WriteLine(" 7) Turn All ON in Room");
                Console.WriteLine(" 8) Turn All OFF in Room");
                Console.WriteLine(" 9) Execute Scene");
                Console.WriteLine("10) List Automation Rules");
                Console.WriteLine("11) Add Automation Rule");
                Console.WriteLine("12) Simulate Sensor (Observer)");
                Console.WriteLine("13) Change Energy Policy (Strategy)");
                Console.WriteLine("14) Show Energy Report");
                Console.WriteLine("15) Undo Last Command");
                Console.WriteLine("16) Adapter Demo (VendorX)");
                Console.WriteLine("17) >>> RUN FULL DEMO (All 7 Patterns) <<<");
                Console.WriteLine(" 0) Exit");
                Console.Write("Choice: ");

                string c = Console.ReadLine();
                Console.WriteLine();

                if (c == "0") running = false;
                else if (c == "1") ListUsers();
                else if (c == "2") AddUser();
                else if (c == "3") ListDevices();
                else if (c == "4") AddDevice();
                else if (c == "5") ToggleDevice();
                else if (c == "6") ShowGroups();
                else if (c == "7") GroupAction(true);
                else if (c == "8") GroupAction(false);
                else if (c == "9") ExecuteScene();
                else if (c == "10") ListRules();
                else if (c == "11") AddRule();
                else if (c == "12") SimulateSensor();
                else if (c == "13") ChangePolicy();
                else if (c == "14") hm.PrintEnergyReport();
                else if (c == "15") hm.History.UndoLast();
                else if (c == "16") AdapterDemo();
                else if (c == "17") RunFullDemo();
                else Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine("Goodbye.");
           

        }

        // ==================== Seed Data ====================
        static void LoadDemoData()
        {
            // Users
            hm.Users.Add(new User("U1", "Alice", Role.Owner));
            hm.Users.Add(new User("U2", "Bob", Role.Member));

            // Devices
            ISmartDevice light1 = DeviceFactory.Create(DeviceType.Light, "D1", "Living Light");
            ISmartDevice light2 = DeviceFactory.Create(DeviceType.Light, "D2", "Bedroom Light");
            ISmartDevice thermo = DeviceFactory.Create(DeviceType.Thermostat, "D3", "Hall Thermostat");
            Sensor sensor = (Sensor)DeviceFactory.Create(DeviceType.Sensor, "D4", "Living Temp");
            hm.Devices.Add(light1);
            hm.Devices.Add(light2);
            hm.Devices.Add(thermo);
            hm.Devices.Add(sensor);

            // Rooms
            Room living = new Room("Living Room");
            living.AddDevice(light1);
            living.AddDevice(sensor);
            hm.Groups.Add(living);

            Room bedroom = new Room("Bedroom");
            bedroom.AddDevice(light2);
            hm.Groups.Add(bedroom);

            // Scene
            Scene goodNight = new Scene("Good Night");
            goodNight.addCommand(new TurnOffCommand(light1));
            goodNight.addCommand(new TurnOffCommand(light2));
            hm.Scenes.Add(goodNight);
            // Rule
            AutomationRule r = new AutomationRule("Cool Down");
            r.SensorId = sensor.Id;
            r.Threshold = 25;
            r.TargetDevice = thermo;
            r.TurnOnWhenAbove = true;
            hm.Rules.Add(r);

            // Observer
            sensor.Subscribe(new Dashboard("Main"));

            // Strategy
            hm.EnergyPolicy = new ComfortPolicy();

            Console.WriteLine("Demo data loaded: " + hm.Users.Count + " users, "
                + hm.Devices.Count + " devices, " + hm.Groups.Count + " rooms.");
        }

        // ==================== UC1: Users ====================
        static void ListUsers()
        {
            Console.WriteLine("--- Users ---");
            foreach (User u in hm.Users) Console.WriteLine("  " + u.GetInfo());
        }

        static void AddUser()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Role: 1=Owner, 2=Member, 3=Guest");
            Console.Write("Choice: ");
            string r = Console.ReadLine();
            Role role = r == "1" ? Role.Owner : (r == "3" ? Role.Guest : Role.Member);
            hm.Users.Add(new User("U" + (hm.Users.Count + 1), name, role));
            Console.WriteLine("Added: " + name + " (" + role + ")");
        }

        // ==================== UC2, UC3: Devices ====================
        static void ListDevices()
        {
            Console.WriteLine("--- Devices ---");
            foreach (ISmartDevice d in hm.Devices)
                Console.WriteLine("  " + d.GetStatus());
        }

        static void AddDevice()
        {
            Console.WriteLine("Type: 1=Light, 2=Thermostat, 3=PowerPlug, 4=Sensor");
            Console.Write("Choice: ");
            string t = Console.ReadLine();
            Console.Write("Name: ");
            string name = Console.ReadLine();

            DeviceType type = DeviceType.Light;
            if (t == "2") type = DeviceType.Thermostat;
            else if (t == "3") type = DeviceType.PowerPlug;
            else if (t == "4") type = DeviceType.Sensor;

            ISmartDevice dev = DeviceFactory.Create(type, "D" + (hm.Devices.Count + 100), name);
            hm.Devices.Add(dev);
            Console.WriteLine("Added: " + dev.GetStatus());
        }

        static void ToggleDevice()
        {
            Console.Write("Device id: ");
            string id = Console.ReadLine();
            ISmartDevice dev = hm.FindDevice(id);
            if (dev == null) { Console.WriteLine("Not found."); return; }
            if (dev.IsOn) dev.TurnOff(); else dev.TurnOn();
            Console.WriteLine(dev.GetStatus());
        }

        // ==================== UC4: Groups (Composite) ====================
        static void ShowGroups()
        {
            Console.WriteLine("--- Groups ---");
            foreach (IDeviseGroup g in hm.Groups)
                g.PrintStructure("  ");
        }

        static void GroupAction(bool on)
        {
            Console.Write("Room name: ");
            string name = Console.ReadLine();
            IDeviseGroup g = hm.FindGroup(name);
            if (g == null) { Console.WriteLine("Not found."); return; }
            if (on) g.TurnAllOn(); else g.TurnAllOff();
        }

        // ==================== UC5: Scenes ====================
        static void ExecuteScene()
        {
            Console.WriteLine("--- Scenes ---");
            for (int i = 0; i < hm.Scenes.Count; i++)
                Console.WriteLine("  " + (i + 1) + ") " + hm.Scenes[i].Name);

            Console.Write("Scene number: ");
            int idx;
            if (!int.TryParse(Console.ReadLine(), out idx)) return;
            if (idx < 1 || idx > hm.Scenes.Count) return;
            hm.Scenes[idx - 1].Execute();
        }
        // ==================== UC6: Rules ====================
        static void ListRules()
        {
            Console.WriteLine("--- Rules ---");
            for (int i = 0; i < hm.Rules.Count; i++)
            {
                AutomationRule r = hm.Rules[i];
                Console.WriteLine("  " + (i + 1) + ") " + r.Name
                    + " | Sensor: " + r.SensorId
                    + " | Threshold: " + r.Threshold
                    + " | Target: " + (r.TargetDevice != null ? r.TargetDevice.Name : "-")
                    + " | " + (r.IsEnabled ? "ON" : "OFF"));
            }
        }

        static void AddRule()
        {
            Console.Write("Sensor id: ");
            string sid = Console.ReadLine();
            if (hm.FindSensor(sid) == null) { Console.WriteLine("Not found."); return; }

            Console.Write("Threshold: ");
            double thr;
            if (!double.TryParse(Console.ReadLine(), out thr)) return;

            Console.Write("Target device id: ");
            string tid = Console.ReadLine();
            ISmartDevice target = hm.FindDevice(tid);
            if (target == null) { Console.WriteLine("Not found."); return; }

            AutomationRule r = new AutomationRule("Rule-" + (hm.Rules.Count + 1));
            r.SensorId = sid;
            r.Threshold = thr;
            r.TargetDevice = target;
            r.TurnOnWhenAbove = true;
            hm.Rules.Add(r);
            Console.WriteLine("Rule added.");
        }

        // ==================== UC7: Sensor Simulation (Observer) ====================
        static void SimulateSensor()
        {
            Console.WriteLine("--- Sensors ---");
            foreach (ISmartDevice d in hm.Devices)
            {
                Sensor s = d as Sensor;
                if (s != null) Console.WriteLine("  " + s.Id + " - " + s.Name + " (current: " + s.Reading + ")");
            }

            Console.Write("Sensor id: ");
            string id = Console.ReadLine();
            Sensor target = hm.FindSensor(id);
            if (target == null) { Console.WriteLine("Not found."); return; }

            Console.Write("New reading: ");
            double val;
            if (!double.TryParse(Console.ReadLine(), out val)) return;

            target.SetReading(val);
            foreach (AutomationRule r in hm.Rules)
                if (r.SensorId == target.Id) r.Evaluate(val);
        }

        // ==================== UC8: Energy Policy (Strategy) ====================
        static void ChangePolicy()
        {
            Console.WriteLine("1) Comfort  2) Eco  3) Away");
            Console.Write("Choice: ");
            string c = Console.ReadLine();

            if (c == "1") hm.EnergyPolicy = new ComfortPolicy();
            else if (c == "2") hm.EnergyPolicy = new EcoPolicy();
            else if (c == "3") hm.EnergyPolicy = new AwayPolicy();
            else return;

            Console.WriteLine("Policy: " + hm.EnergyPolicy.Name);
            hm.PrintEnergyReport();
        }

        // ==================== Adapter Demo ====================
        static void AdapterDemo()
        {
            VendorXAdapter a = new VendorXAdapter(new VendorXDevice("VX1", "VendorX Bulb"));
            hm.Devices.Add(a);
            Console.WriteLine(a.GetStatus());
            a.TurnOn();
            Console.WriteLine(a.GetStatus());
        }

        // ==================== FULL DEMO ====================
        static void RunFullDemo()
        {
            Console.WriteLine("=== Full Demo: All 7 Patterns ===");

            Console.WriteLine("\n[1] Singleton: " + (HomeManager.Instance == HomeManager.Instance));

            Console.WriteLine("\n[2] Factory:");
            ISmartDevice demo = DeviceFactory.Create(DeviceType.Light, "DEMO1", "Demo Light");
            Console.WriteLine("  Created: " + demo.Name);
            Console.WriteLine("\n[3] Adapter:");
            VendorXAdapter vx = new VendorXAdapter(new VendorXDevice("VX-D", "Demo VendorX"));
            vx.TurnOn();
            Console.WriteLine("  " + vx.GetStatus());

            Console.WriteLine("\n[4] Composite:");
            IDeviseGroup g = hm.FindGroup("Living Room");
            if (g != null) g.TurnAllOn();

            Console.WriteLine("\n[5] Observer:");
            Sensor s = null;
            foreach (ISmartDevice d in hm.Devices)
            {
                Sensor tmp = d as Sensor;
                if (tmp != null) { s = tmp; break; }
            }
            if (s != null) s.SetReading(30);

            Console.WriteLine("\n[6] Strategy:");
            hm.EnergyPolicy = new EcoPolicy();
            hm.PrintEnergyReport();

            Console.WriteLine("\n[7] Command:");
            hm.History.ExecuteCommand(new TurnOnCommand(demo));
            Console.WriteLine("  ON? " + demo.IsOn);
            hm.History.UndoLast();
            Console.WriteLine("  After Undo, ON? " + demo.IsOn);

            Console.WriteLine("\n=== Demo Complete ===");

        }
    }
}
