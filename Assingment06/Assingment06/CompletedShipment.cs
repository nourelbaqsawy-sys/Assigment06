using System;

namespace Assingment06
{
    internal sealed class CompletedShipment : Shipments
    {
        public CompletedShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress)
            : base(tracking_code, weight, description, deliveryAddress)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Completed Shipment");
            PrintBaseDetails();
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
            Console.WriteLine("Status        : Completed");
        }
    }
}
