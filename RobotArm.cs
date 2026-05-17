using SmartFactory_C_.Enums;
using SmartFactory_C_.Models;

namespace SmartFactory_C_.Machines;

public class RobotArm : Machine
{
    public RobotArm(string name) : base(name) { }

    public override void Process(Product product)
    {
        if (Status != MachineStatus.Running) return;

        Console.WriteLine($"[ROBOT] {Name} asambleaza produsul {product.Id}...");
        product.Status = ProductStatus.Assembled;

        if (random.Next(1, 101) > Efficiency)
        {
            Status = MachineStatus.Error;
            Console.WriteLine($"[EROARE] {Name} s-a blocat in timpul asamblarii!");
        }
    }
}