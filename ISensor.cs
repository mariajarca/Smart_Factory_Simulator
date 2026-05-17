namespace SmartFactory_C_.Sensors;

public interface ISensor
{
    string Name { get; }
    double ReadValue();
    bool IsDangerous(double value);
    string GetAlertMessage(double value);
}
