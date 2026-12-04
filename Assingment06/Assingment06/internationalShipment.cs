using System;

namespace Assingment06
{
    internal class InternationalShipment : Shipment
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

        // Old property name kept for compatibility with the previous file.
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

        public InternationalShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress, decimal customsFee, string destinationCountry)
            : base(tracking_code, weight, description, deliveryAddress)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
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

        // Kept from the previous version of the project.
        public void DisplayShipmentDetails()
        {
            PrintShipment();
        }
    }

    // Old class name kept for existing code.
    internal class internationalShipment : InternationalShipment
    {
        public internationalShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress, decimal customsFee, string destinationCountry)
            : base(tracking_code, weight, description, deliveryAddress, customsFee, destinationCountry)
        {
        }
    }
}
