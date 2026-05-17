using SmartFactory_C_.Enums;
using SmartFactory_C_.Machines;

namespace SmartFactory_C_.Models;

public class ProductionLine
{
    public string Name { get; }
    private List<Machine> machines = new List<Machine>();

    public int CompletedProducts { get; private set; }
    public int RejectedProducts { get; private set; }

    public ProductionLine(string name)
    {
        Name = name;
    }

    public void AddMachine(Machine machine)
    {
        machines.Add(machine);
    }

    public void Start()
    {
        Console.WriteLine($"\n=== PORNIRE LINIE: {Name} ===");

        foreach (Machine machine in machines)
            machine.Start();
    }

    public void Stop()
    {
        Console.WriteLine($"\n=== OPRIRE LINIE: {Name} ===");

        foreach (Machine machine in machines)
            machine.Stop();
    }

    public void ProcessProduct(Product product, Worker technician)
    {
        Console.WriteLine($"\n--- PRODUS #{product.Id}: {product.Name} ---");

        foreach (Machine machine in machines)
        {
            if (machine.Status == MachineStatus.Error)
            {
                technician.FixMachine(machine);
            }

            machine.Process(product);
            Thread.Sleep(700);

            if (product.Status == ProductStatus.Rejected)
            {
                RejectedProducts++;
                Console.WriteLine($"[FINAL] Produsul {product.Id} a fost respins.");
                return;
            }
        }

        product.Status = ProductStatus.Completed;
        CompletedProducts++;
        Console.WriteLine($"[FINAL] Produsul {product.Id} a fost finalizat cu succes.");
    }

    public void ShowMachineStatus()
    {
        Console.WriteLine("\n=== STATUS MASINARII ===");

        foreach (Machine machine in machines)
        {
            Console.WriteLine($"{machine.Name} | Status: {machine.Status} | Eficienta: {machine.Efficiency}%");
        }
    }
}