# Smart Home Automation System

A C# console application demonstrating 7 software design patterns in a simulated 
smart home environment. Users can manage devices, group rooms, automate sensor alerts,
switch energy policies, and undo actions interactively.

## How to Run

1. Open the `.sln` file in **Visual Studio**.
2. Press **F5** (or click **Start**) to build and run the application.
3. Enter **17** in the console menu to run the full end-to-end demo.

## Design Patterns Used

| Pattern | Where | What It Does |
| :--- | :--- | :--- |
| **Singleton** | `HomeManager.cs` | One shared instance of the system |
| **Factory** | `DeviceFactory.cs` | Creates devices by type |
| **Adapter** | `VendorXAdapter.cs` | Adapts VendorX devices to `ISmartDevice` |
| **Composite** | `Room.cs`, `DeviceGroup.cs` | Group devices, apply one action to all |
| **Observer** | `Sensor.cs`, `Dashboard.cs` | Sensor notifies Dashboards on change |
| **Strategy** | `Comfort/Eco/AwayPolicy` | Switch energy policy at runtime |
| **Command** | `TurnOnCommand`, `CommandHistory` | Execute + Undo actions |

## Menu Options

1. Create Device (Factory)
2. Connect Third-Party Device (Adapter)
3. Turn Device On
4. Turn Device Off
5. Undo Last Action (Command)
6. Redo Last Action (Command)
7. Create Room / Device Group (Composite)
8. Toggle All Devices in Room
9. Attach Dashboard to Sensor (Observer)
10. Trigger Sensor Event
11. Set Comfort Energy Policy (Strategy)
12. Set Eco Energy Policy (Strategy)
13. Set Away Energy Policy (Strategy)
14. View System Status (Singleton)
15. View Command History
16. Reset System
17. Run Full Demo (All Patterns)

## Project Structure

```text
SmartHomeAutomation/
├── Program.cs
├── Core/
│   └── HomeManager.cs
├── Devices/
│   ├── ISmartDevice.cs
│   ├── DeviceFactory.cs
│   └── VendorXAdapter.cs
├── Grouping/
│   ├── Room.cs
│   └── DeviceGroup.cs
├── Monitoring/
│   ├── Sensor.cs
│   └── Dashboard.cs
├── Policies/
│   ├── IEnergyPolicy.cs
│   ├── ComfortPolicy.cs
│   ├── EcoPolicy.cs
│   └── AwayPolicy.cs
└── Commands/
    ├── ICommand.cs
    ├── TurnOnCommand.cs
    └── CommandHistory.cs