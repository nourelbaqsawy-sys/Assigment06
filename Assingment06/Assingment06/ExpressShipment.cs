using System;

namespace Assingment06
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value > 0)
                    extraFee = value;
                else
                    extraFee = 0;
            }
        }

        public override double EstimatedCost
        {
            get
            {
                return DeliveryFee + Weight * 5 + (double)ExtraFee;
            }
        }

        public ExpressShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress, decimal extraFee)
            : base(tracking_code, weight, description, deliveryAddress)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Express Shipment");
            PrintBaseDetails();
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        // Kept from the previous version of the project.
        public void DisplayShipmentDetails()
        {
            PrintShipment();
        }
    }
}
