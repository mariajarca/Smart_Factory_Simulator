using SmartFactory_C_.Enums;
using SmartFactory_C_.Models;

namespace SmartFactory_C_.Machines;

public abstract class Machine
{
    public string Name { get; }
    public MachineStatus Status { get; protected set; }
    public int Efficiency { get; protected set; }

    protected static Random random = new Random();

    protected Machine(string name)
    {
        Name = name;
        Status = MachineStatus.Stopped;
        Efficiency = random.Next(75, 101);
    }

    public virtual void Start()
    {
        Status = MachineStatus.Running;
        Console.WriteLine($"[OK] {Name} a pornit.");
    }

    public virtual void Stop()
    {
        Status = MachineStatus.Stopped;
        Console.WriteLine($"[STOP] {Name} s-a oprit.");
    }

    public virtual void Repair()
    {
        Status = MachineStatus.Running;
        Efficiency = random.Next(80, 101);
        Console.WriteLine($"[MENTENANTA] {Name} a fost reparata. Eficienta: {Efficiency}%");
    }

    public abstract void Process(Product product);
}
