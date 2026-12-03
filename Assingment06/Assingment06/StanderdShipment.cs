using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal class StanderdShipment : Shipments
    {
       public StanderdShipment()
        {

        }
        public StanderdShipment(string tracking_code, int weight, string description, DeliveryAddress deliveryAddress) : base(tracking_code, weight, description, deliveryAddress)
        {
            TrackingCode = tracking_code;
            Weight = weight;
            Description = description;
            Destination = deliveryAddress;
        }
    }
    
}

