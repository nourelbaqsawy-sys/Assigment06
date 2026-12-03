using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;


namespace Assingment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            deliveryCenter DC = new deliveryCenter();
            DeliveryAddress add01 = new DeliveryAddress("Cairo", "El-Maadi", 12);
            DeliveryAddress add02 = new DeliveryAddress("Damietta", "El-Aser", 15);
            DeliveryAddress add03 = new DeliveryAddress("Alex", "El-Montazah", 20);
            DeliveryAddress add04 = new DeliveryAddress("Canada", "Toronto", 25);
            Shipments ship1 = new StanderdShipment("123-c", 5, "Laptop", add01);
            Shipments ship2 = new ExpressShipment("456-aa", 10, "Mobile", add02, 50);
            Shipments ship3 = new StanderdShipment("789-DF", 15, "Tablet", add03);
            Shipments ship4 = new ExpressShipment("101-AAA", 20, "Camera", add04, 100);

            DC.AddShipment(ship1);
            DC.AddShipment(ship2);
            DC.AddShipment(ship3);
            DC.AddShipment(ship4);

            //Console.WriteLine("Enter the name of the delivery center:");
            //DC.Centername = Console.ReadLine();

            //Console.Write("City: ");
            //string City = Console.ReadLine();
            //Console.Write("Street: ");
            //string Street = Console.ReadLine();
            //Console.Write("Building Number: ");
            //int BuildingNumber = int.TryParse(Console.ReadLine(), out BuildingNumber) ? BuildingNumber : 0;
            //Console.WriteLine("Enter the tracking code, weight, description, and extra fee for the shipment:");
            //Console.Write("Tracking Code:");
            //string trackingCode = Console.ReadLine();
            //Console.Write("Weight:");
            //int weight = int.TryParse(Console.ReadLine(), out weight) ? weight : 0;
            //Console.Write("Description:");
            //string description = Console.ReadLine();
            //Console.Write("Extra Fee:");
            //decimal extraFee = decimal.TryParse(Console.ReadLine(), out extraFee) ? extraFee : 0;

            //DeliveryAddress add05 = new DeliveryAddress(City, Street, BuildingNumber);
            //Shipments ship05 = new StanderdShipment(trackingCode, weight, description, add05);

            //DC.AddShipment(ship05);

            DC.DisplayShipments("101-AAA");
            Console.WriteLine("==========================================");
            DC.RemoveShipment("456-aa");
            Console.WriteLine("============================================");
            DC.FIndShipment("789-DF");
            Console.WriteLine("==================================================");
            DC.FIndShipment("456-aa");
            Console.WriteLine("===================================================");
            DC.DisplayShipments("789-DF");
            //DC.Centername = "My Delivery Center";




        }
    }
}
