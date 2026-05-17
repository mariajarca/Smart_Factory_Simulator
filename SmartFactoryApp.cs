using SmartFactory_C_.Machines;
using SmartFactory_C_.Models;
using SmartFactory_C_.Sensors;

namespace SmartFactory_C_.Systems;

public class SmartFactoryApp
{
    private ProductionLine productionLine;
    private AlertSystem alertSystem;
    private SecuritySystem securitySystem;
    private List<ISensor> sensors;
    private Worker operatorWorker;
    private Worker technician;

    public SmartFactoryApp()
    {
        productionLine = new ProductionLine("Linia A - Electronice");

        productionLine.AddMachine(new RobotArm("Robot ARM-100"));
        productionLine.AddMachine(new QualityScanner("Scanner QC-200"));
        productionLine.AddMachine(new PackagingMachine("PackMaster 3000"));

        sensors = new List<ISensor>
        {
            new TemperatureSensor("Senzor temperatura hala"),
            new HumiditySensor("Senzor umiditate hala")
        };

        alertSystem = new AlertSystem();
        securitySystem = new SecuritySystem();

        operatorWorker = new Worker("Maria", "Operator");
        technician = new Worker("Andrei", "Technician");
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            ShowMenu();

            Console.Write("Alege optiunea: ");
            string? option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    StartDemo();
                    break;

                case "2":
                    RunOneProductionCycle();
                    break;

                case "3":
                    productionLine.ShowMachineStatus();
                    break;

                case "4":
                    alertSystem.CheckSensors(sensors);
                    break;

                case "5":
                    ShowReport();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Aplicatia se inchide...");
                    break;

                default:
                    Console.WriteLine("Optiune invalida.");
                    break;
            }

            Console.WriteLine("\nApasa orice tasta pentru a continua...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine("======================================");
        Console.WriteLine("      SMART FACTORY SIMULATOR");
        Console.WriteLine("======================================");
        Console.WriteLine("1. Ruleaza demo complet");
        Console.WriteLine("2. Ruleaza un ciclu de productie");
        Console.WriteLine("3. Afiseaza status masinarii");
        Console.WriteLine("4. Verifica senzori");
        Console.WriteLine("5. Afiseaza raport fabrica");
        Console.WriteLine("0. Iesire");
        Console.WriteLine("======================================");
    }

    private void StartDemo()
    {
        Console.Clear();

        Console.WriteLine("Pornire demo Smart Factory...\n");

        securitySystem.CheckAccess(operatorWorker);

        productionLine.Start();

        for (int i = 1; i <= 5; i++)
        {
            alertSystem.CheckSensors(sensors);

            Product product = new Product(i, "Modul electronic");
            productionLine.ProcessProduct(product, technician);
        }

        productionLine.Stop();

        ShowReport();
    }

    private void RunOneProductionCycle()
    {
        productionLine.Start();

        alertSystem.CheckSensors(sensors);

        Random random = new Random();
        int id = random.Next(100, 999);

        Product product = new Product(id, "Componenta smart");
        productionLine.ProcessProduct(product, technician);

        productionLine.Stop();
    }

    private void ShowReport()
    {
        Console.WriteLine("\n=== RAPORT FINAL FABRICA ===");
        Console.WriteLine($"Produse finalizate: {productionLine.CompletedProducts}");
        Console.WriteLine($"Produse respinse: {productionLine.RejectedProducts}");
        Console.WriteLine($"Alerte generate: {alertSystem.TotalAlerts}");
        Console.WriteLine("============================");
    }
}