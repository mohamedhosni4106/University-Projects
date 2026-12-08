namespace SmartHome
{
    public enum Role
    {
        Owner,
        Member,
        Guest
    }
    public enum DeviceStatus
    {
        Connected,
        DisConnected,
        Faulty
    }
    public enum DeviceType
    {
        Light,
        Thermostat,
        PowerPlug,
        Sensor
    }
}