using SmartFactory_C_.Machines;

namespace SmartFactory_C_.Models;

public class Worker
{
    public string Name { get; }
    public string Role { get; }

    public Worker(string name, string role)
    {
        Name = name;
        Role = role;
    }

    public void FixMachine(Machine machine)
    {
        Console.WriteLine($"[ANGAJAT] {Name}, rol {Role}, verifica {machine.Name}.");
        machine.Repair();
    }
}
