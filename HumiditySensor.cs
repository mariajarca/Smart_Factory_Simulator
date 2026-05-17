namespace SmartFactory_C_.Sensors;

public class HumiditySensor : ISensor
{
    private static Random random = new Random();

    public string Name { get; }

    public HumiditySensor(string name)
    {
        Name = name;
    }

    public double ReadValue()
    {
        return random.Next(30, 100);
    }

    public bool IsDangerous(double value)
    {
        return value > 80;
    }

    public string GetAlertMessage(double value)
    {
        return $"Umiditate prea mare: {value}%";
    }
}