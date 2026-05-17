using SmartFactory_C_.Sensors;

namespace SmartFactory_C_.Systems;

public class AlertSystem
{
    public int TotalAlerts { get; private set; }

    public void CheckSensors(List<ISensor> sensors)
    {
        Console.WriteLine("\n=== MONITORIZARE SENZORI ===");

        foreach (ISensor sensor in sensors)
        {
            double value = sensor.ReadValue();
            Console.WriteLine($"{sensor.Name}: {value}");

            if (sensor.IsDangerous(value))
            {
                TotalAlerts++;
                Console.WriteLine($"[ALERTA] {sensor.GetAlertMessage(value)}");
            }
        }
    }
}
