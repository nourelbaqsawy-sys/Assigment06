using System;

namespace Assingment06
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress, decimal customsFee, string destinationCountry, string status)
            : base(tracking_code, weight, description, deliveryAddress, customsFee, destinationCountry, status)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority International Customs Report");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee:0.##} EGP");
        }
    }
}
