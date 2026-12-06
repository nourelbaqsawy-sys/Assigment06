using System;

namespace Assingment06
{
    internal class InternationalShipment : Shipments , ITrackable, IInsurable
    {
        private decimal customsFee;
        private string destinationCountry = "Unknown";

       
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value > 0)
                    customsFee = value;
                else
                    customsFee = 0;
            }
        }

        public decimal CustomFee
        {
            get { return CustomsFee; }
            set { CustomsFee = value; }
        }

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public override double EstimatedCost
        {
            get
            {
                return DeliveryFee + Weight * 5 + (double)CustomsFee;
            }
        }

        public InternationalShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress, decimal customsFee, string destinationCountry , string status)
            : base(tracking_code, weight, description, deliveryAddress, status)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
            Status = status;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("International Shipment");
            PrintBaseDetails();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost:0.##} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee:0.##} EGP");
        }

        public void DisplayShipmentDetails()
        {
            PrintShipment();
        }

       public override decimal CalculateInsurance()
        {
            return (decimal)(EstimatedCost * 0.12);
        }
    }
}
