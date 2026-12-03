using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal class ExpressShipment: Shipments
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            { 
                if (value > 0)
                {
                    extraFee = value;
                }
                else
                {
                    extraFee = 0;
                }
            }
        }

        public override double EstimatedCost
        {
            get
            {
                return Deliveryfee + Weight * 5 + (double)ExtraFee;
            }
        }

        public ExpressShipment(string tracking_code, int weight, string description, DeliveryAddress deliveryAddress, decimal extraFee) : base(tracking_code, weight, description, deliveryAddress)
        {
            TrackingCode = tracking_code;
            Weight = weight;
            Description = description;
            Destination = deliveryAddress;
            ExtraFee = extraFee;
        }

        public void DisplayShipmentDetails()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {Deliveryfee}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }
}
