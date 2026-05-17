using SmartFactory_C_.Enums;
using SmartFactory_C_.Models;

namespace SmartFactory_C_.Machines;

public class PackagingMachine : Machine
{
    public PackagingMachine(string name) : base(name) { }

    public override void Process(Product product)
    {
        if (Status != MachineStatus.Running) return;
        if (product.Status == ProductStatus.Rejected) return;

        Console.WriteLine($"[AMBALARE] {Name} ambaleaza produsul {product.Id}...");
        product.Status = ProductStatus.Packaged;

        if (random.Next(1, 101) > Efficiency)
        {
            Status = MachineStatus.Error;
            Console.WriteLine($"[EROARE] {Name} are o defectiune la ambalare!");
        }
    }
}