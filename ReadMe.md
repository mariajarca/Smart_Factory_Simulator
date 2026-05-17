# Smart Factory Simulator — C# / .NET

Simulator de fabrică inteligentă cu interfață în consolă, scris în C#. Demonstrează concepte de bază și intermediare de POO printr-un scenariu realist: o linie de producție cu roboți, scanere de calitate, senzori de mediu și un sistem de securitate.

## Cum rulezi

```bash
cd SmartFactory_C_
dotnet run
```

La pornire apare un meniu interactiv cu 5 opțiuni.

## Structura proiectului

```
SmartFactory_C_/
├── Enums/
│   ├── MachineStatus.cs       # Stopped, Running, Error, Maintenance
│   └── ProductStatus.cs       # Created, Assembled, Checked, Packaged, Rejected, Completed
├── Machines/
│   ├── Machine.cs             # Clasa abstracta de baza
│   ├── RobotArm.cs            # Asamblare
│   ├── QualityScanner.cs      # Control calitate (12% sansa de rejectare)
│   └── PackagingMachine.cs    # Ambalare
├── Models/
│   ├── Product.cs             # Produsul care trece prin linie
│   ├── ProductionLine.cs      # Orchestreaza masinile si produsele
│   └── Worker.cs              # Angajat care repara masinile defecte
├── Sensors/
│   ├── ISensor.cs             # Interfata comuna pentru senzori
│   ├── TemperatureSensor.cs   # Periculos peste 70°C
│   └── HumiditySensor.cs      # Periculos peste 80%
├── Systems/
│   ├── AlertSystem.cs         # Citeste senzorii si genereaza alerte
│   ├── SecuritySystem.cs      # Verifica daca angajatul are acces
│   └── SmartFactoryApp.cs     # Aplicatia principala, meniul, logica de rulare
└── Program.cs                 # Entry point
```

## Concepte POO demonstrate

**Clasa abstracta si mostenire** — `Machine` este clasa abstracta cu metoda abstracta `Process(Product)`. `RobotArm`, `QualityScanner` si `PackagingMachine` o extind si implementeaza fiecare `Process` diferit. `Start`, `Stop` si `Repair` sunt virtuale si pot fi suprascrise.

**Polimorfism** — `ProductionLine` stocheaza o lista de `Machine` si apeleaza `machine.Process(product)` fara sa stie tipul concret. Fiecare masina se comporta diferit la acelasi apel.

**Interfata** — `ISensor` defineste contractul: `ReadValue()`, `IsDangerous()`, `GetAlertMessage()`. `TemperatureSensor` si `HumiditySensor` implementeaza interfata independent. `AlertSystem` lucreaza cu `List<ISensor>` fara sa cunoasca tipurile concrete.

**Encapsulare** — Proprietatile sunt `public` cu setter `protected` pe masini (`Status`, `Efficiency`). Campurile interne (`machines`, `sensors`) sunt private. Starea produsului se modifica doar prin metodele masinilor.

**Enums** — `MachineStatus` si `ProductStatus` inlocuiesc string-urile magice si fac codul explicit si type-safe.

**Compozitie** — `ProductionLine` contine masini. `SmartFactoryApp` contine linia de productie, sistemul de alerte, sistemul de securitate, senzorii si angajatii. Nicio mostenire fortata acolo unde nu e nevoie.

**Separarea responsabilitatilor** — Fiecare clasa are un singur scop: `AlertSystem` doar monitorizeaza senzori, `SecuritySystem` doar verifica accesul, `Worker` doar repara masini, `ProductionLine` doar orchestreaza fluxul.

## Fluxul unui produs

1. Produsul intra in linie cu statusul `Created`.
2. `RobotArm` il asambleaza → status `Assembled`. Daca eficienta e depasita, masina intra in `Error`.
3. `QualityScanner` il verifica → `Checked` sau `Rejected` (12% sansa). Daca e respins, produsul iese din linie imediat.
4. `PackagingMachine` il ambaleaza → `Packaged`. La final devine `Completed`.
5. La fiecare masina in stare `Error`, tehnicianul (`Worker`) o repara automat inainte de procesare.

## Meniul aplicatiei

| Optiune | Ce face |
|---------|---------|
| 1 | Demo complet: verifica accesul, ruleaza 5 produse, afiseaza raport |
| 2 | Un singur ciclu cu produs aleatoriu |
| 3 | Statusul curent al tuturor masinilor |
| 4 | Citeste senzorii si afiseaza alertele |
| 5 | Raport: produse finalizate, respinse, alerte totale |