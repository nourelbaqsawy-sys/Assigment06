using System;

namespace Assingment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // =========================
            // Part 01 - Theoretical Questions
            // =========================

            // Q1 - Overloading, Overriding, and Binding
            // a) Method Overloading means using the same method name more than once in the
            // same class, but with different parameter lists (different number or types of
            // parameters). The compiler chooses which overloaded method to call, so it is
            // an example of compile-time polymorphism.
            //
            // Method Overriding means a child class gives a new implementation to an
            // inherited virtual method using the same signature. The method that runs
            // depends on the real object type, so it is an example of run-time polymorphism.
            //
            // b) Static Binding happens at compile time. The compiler decides which method
            // to call using the declared type and the method signature. It is used with
            // methods that are not virtual.
            //
            // Dynamic Binding happens at run time. When a virtual method is called through
            // a base-class reference, C# checks the real object type and runs its override.
            //
            // Q2 - Sealed Classes and Methods
            // a) sealed on a class prevents other classes from inheriting from it.
            // CompletedShipment is sealed, so another class cannot inherit from it.
            //
            // b) A sealed class prevents inheritance from the whole class. A sealed method
            // prevents child classes from overriding that specific method again.
            //
            // c) A sealed method cannot be overridden again. It must be an override of a
            // virtual method, and the sealed keyword stops further overriding at compile time.

            // =========================
            // Part 02 - Practical
            // =========================

            // a) Create a Driver.
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");

            // b) Create a DeliveryCenter.
            DeliveryCenter DC = new DeliveryCenter();

            // c) Assign the Driver to the DeliveryCenter.
            DC.Centername = "Main Delivery Center";
            DC.Driver = driver;

            // d) Create one StandardShipment.
            DeliveryAddress add01 = new DeliveryAddress("Cairo", "El-Maadi", 12);
            Shipment ship1 = new StandardShipment("SH001", 3, "Laptop", add01);
            ship1.Updatefee(80);

            // e) Create one ExpressShipment.
            DeliveryAddress add02 = new DeliveryAddress("Damietta", "El-Aser", 15);
            Shipment ship2 = new ExpressShipment("SH002", 2, "Mobile Phone", add02, 30m);
            ship2.Updatefee(60);

            // f) Create one InternationalShipment.
            DeliveryAddress add03 = new DeliveryAddress("Alex", "El-Montazah", 20);
            Shipment ship3 = new InternationalShipment("SH003", 8, "Television", add03, 100m, "Germany");
            ship3.Updatefee(120);

            // g) Add all shipments to the DeliveryCenter.
            DC.AddShipment(ship1);
            DC.AddShipment(ship2);
            DC.AddShipment(ship3);

            // h) Print all shipments using PrintAllShipments().
            DC.PrintAllShipments();

            // i) Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            Console.WriteLine();
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(ship1);
            DeliveryHelper.PrintShipmentDetails(ship2);
            DeliveryHelper.PrintShipmentDetails(ship3);

            // j) Demonstrate both versions of UpdateWeight().
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight : {ship1.Weight:0.##} KG");

            ship1.UpdateWeight(5);
            Console.WriteLine($"Updated Weight  : {ship1.Weight:0.##} KG");

            ship1.UpdateWeight(0.5);
            Console.WriteLine($"Updated Weight After Packing : {ship1.Weight:0.##} KG");

            // k) Build a Shipment[] with different shipment types and print in a loop.
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");

            Shipment[] mixedShipments = { ship1, ship2, ship3 };

            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
            }

            // l) Demonstrate the sealed class and sealed method.
            CompletedShipment completedShipment = new CompletedShipment(
                "SH004", 1, "Documents",
                new DeliveryAddress("Cairo", "Nasr City", 10));

            PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment(
                "SH005", 4, "Laptop", new DeliveryAddress("Cairo", "New Cairo", 8),
                75m, "France");

            // CompletedShipment is sealed, so this is not allowed:
            // class MyCompletedShipment : CompletedShipment { }
            //
            // GenerateCustomsReport() is sealed in PriorityInternationalShipment.
            // A class inheriting from PriorityInternationalShipment cannot override it again.
            priorityShipment.GenerateCustomsReport();

            // completedShipment is created to demonstrate the sealed class.
            // It can still be used normally; it just cannot be a parent class.

            Console.WriteLine("==========================================");
        }
    }
}
