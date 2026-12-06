using System;

namespace Assingment06
{
    internal class StandardShipment : Shipments , ITrackable, IInsurable
    {
        override public decimal CalculateInsurance()
        {
            return (decimal)(EstimatedCost * 0.05);
        }
        public override double EstimatedCost
        {
            get
            {
                return DeliveryFee + Weight * 5;
            }
        }

        public StandardShipment()
            : base()
        {
        }

        public StandardShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress ,string status)
            : base(tracking_code, weight, description, deliveryAddress, status)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Standard Shipment");
            PrintBaseDetails();
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        public void updateStatus(string status)
        {
            Status = status;
        }
    }

}
