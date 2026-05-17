using SmartFactory_C_.Models;

namespace SmartFactory_C_.Systems;

public class SecuritySystem
{
    public void CheckAccess(Worker worker)
    {
        Console.WriteLine("\n=== SISTEM DE SECURITATE ===");

        if (worker.Role == "Operator" || worker.Role == "Manager" || worker.Role == "Technician")
            Console.WriteLine($"[ACCES PERMIS] {worker.Name} poate intra in fabrica.");
        else
            Console.WriteLine($"[ACCES RESPINS] {worker.Name} nu are permisiune.");
    }
}