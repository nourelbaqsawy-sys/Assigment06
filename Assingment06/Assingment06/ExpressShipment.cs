using System;

namespace Assingment06
{
    internal class ExpressShipment : Shipments , ITrackable, IInsurable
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

        public ExpressShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress, decimal extraFee , string status)
            : base(tracking_code, weight, description, deliveryAddress, status)
        {
            ExtraFee = extraFee;
            Status = status;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Express Shipment");
            PrintBaseDetails();
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        public void DisplayShipmentDetails()
        {
            PrintShipment();
        }
        
        public override decimal CalculateInsurance()
        {
            return (decimal)(EstimatedCost * 0.08);
        }
    }
}
