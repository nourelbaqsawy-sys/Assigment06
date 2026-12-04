using System;

namespace Assingment06
{
    internal class StandardShipment : Shipment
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

    // Old spelling kept for code that used StanderdShipment in Assignment 02.
    internal class StanderdShipment : StandardShipment
    {
        public StanderdShipment()
            : base()
        {
        }

        public StanderdShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress)
            : base(tracking_code, weight, description, deliveryAddress)
        {
        }
    }
}
