using SmartFactory_C_.Enums;
using SmartFactory_C_.Models;

namespace SmartFactory_C_.Machines;

public class QualityScanner : Machine
{
    public QualityScanner(string name) : base(name) { }

    public override void Process(Product product)
    {
        if (Status != MachineStatus.Running) return;

        Console.WriteLine($"[SCANARE] {Name} verifica produsul {product.Id}...");

        int chance = random.Next(1, 101);

        if (chance <= 12)
        {
            product.Status = ProductStatus.Rejected;
            Console.WriteLine($"[RESPINS] Produsul {product.Id} nu a trecut controlul calitatii.");
        }
        else
        {
            product.Status = ProductStatus.Checked;
            Console.WriteLine($"[OK] Produsul {product.Id} a trecut controlul calitatii.");
        }
    }
}