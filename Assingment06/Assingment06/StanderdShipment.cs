using System;

namespace Assingment06
{
    internal class StandardShipment : Shipments
    {
        public StandardShipment()
            : base()
        {
        }

        public StandardShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress)
            : base(tracking_code, weight, description, deliveryAddress)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Standard Shipment");
            PrintBaseDetails();
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }
    }

   
}
