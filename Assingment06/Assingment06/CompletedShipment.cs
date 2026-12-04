using System;

namespace Assingment06
{
    // A sealed class cannot be inherited by another class.
    internal sealed class CompletedShipment : Shipment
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
