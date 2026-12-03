using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal class internationalShipment : Shipments
    {
        public decimal CustomFee { get; set { if (CustomFee > 0) { CustomFee = value; } else { CustomFee = 0; } } }
        public string? DestinationCountry
        {
            get; set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    DestinationCountry = value;
            }
        }

        override public double EstimatedCost
        {
            get
            {
                return Deliveryfee + Weight * 5 + (double)CustomFee;
            }
        }

        public internationalShipment(string tracking_code, int weight, string description, DeliveryAddress deliveryAddress, decimal customFee, string destinationCountry) : base(tracking_code, weight, description, deliveryAddress)
        {
            TrackingCode = tracking_code;
            Weight = weight;
            Description = description;
            Destination = deliveryAddress;
            CustomFee = customFee;
            DestinationCountry = destinationCountry;
        }

        public void DisplayShipmentDetails()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {Deliveryfee}");
            Console.WriteLine($"Custom Fee: {CustomFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");

        }


    }
}
