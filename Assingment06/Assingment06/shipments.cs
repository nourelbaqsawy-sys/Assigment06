using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal class Shipments
    {
        public Shipments()
        {

        }

        private string? trackingcode;
        public string? TrackingCode { get { 
                if (string.IsNullOrWhiteSpace(trackingcode))
                {
                    trackingcode = "Unknown";
                }
                return trackingcode; } set; }

        private string description;
        public string Description
        {
            get
            { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        private int _weight;
        public int Weight
        {
            get { return _weight; }
            set
            {
                if (_weight > 0)
                {
                    _weight = value;
                }
            }
        }

        private double deliveryfee;
        public double Deliveryfee { get; private set { if (deliveryfee > 0) { deliveryfee = value; } } }

        public virtual double EstimatedCost
        {
            get
            {
                return deliveryfee + _weight * 5;
            }
        }

        public Shipments(string tracking_code)
        {
            trackingcode = tracking_code;
            Weight = 1;
            Description = "Unknown";
            Destination = new DeliveryAddress("unknown", "unknown", 0);
            Deliveryfee = 50;
        }

        public Shipments(string tracking_code, int weight, string description, DeliveryAddress deliveryAddress)
        {
            trackingcode = tracking_code;
            _weight = weight;
            Description = description;
            this.Destination = deliveryAddress;
            deliveryfee = 50;
        }

        public void Printallinfo()
        {
            Console.WriteLine($"tracking code: {TrackingCode},weight:{Weight}, description:{Description},destination:{Destination}, estimated fee : {EstimatedCost}");
        }

        public double Updatefee(double deliveryfee)
        {
            if (Deliveryfee > 0)
            {
                return Deliveryfee = deliveryfee;
            }
            else
                return Deliveryfee;
        }

        override public string ToString()
        {
            return $"Tracking Code: --, Weight: 0, Description: ---, Destination: ---, Estimated Cost: 0";
        }

    }
}
