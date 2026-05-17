namespace SmartFactory_C_.Sensors;

public class TemperatureSensor : ISensor
{
    private static Random random = new Random();

    public string Name { get; }

    public TemperatureSensor(string name)
    {
        Name = name;
    }

    public double ReadValue()
    {
        return random.Next(20, 95);
    }

    public bool IsDangerous(double value)
    {
        return value > 70;
    }

    public string GetAlertMessage(double value)
    {
        return $"Temperatura critica: {value}°C";
    }
}