using System;

namespace Assingment06
{
    // This is the old Assignment 02 base class name.
    // It is kept so the old members and code style are not lost.
    internal class Shipments
    {
        private string trackingcode;
        private string description;
        private double _weight;
        private double deliveryfee;

        public string TrackingCode
        {
            get { return trackingcode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingcode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public double DeliveryFee
        {
            get { return deliveryfee; }
            private set
            {
                if (value > 0)
                    deliveryfee = value;
            }
        }

        // Kept with the old spelling from Assignment 02.
        public double Deliveryfee
        {
            get { return DeliveryFee; }
            private set { DeliveryFee = value; }
        }

        public virtual double EstimatedCost
        {
            get
            {
                return DeliveryFee + Weight * 5;
            }
        }

        public Shipments()
            : this("Unknown", 1, "Unknown", new DeliveryAddress("unknown", "unknown", 0))
        {
        }

        public Shipments(string tracking_code)
            : this(tracking_code, 1, "Unknown", new DeliveryAddress("unknown", "unknown", 0))
        {
        }

        public Shipments(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress)
        {
            trackingcode = string.IsNullOrWhiteSpace(tracking_code) ? "Unknown" : tracking_code;
            _weight = weight > 0 ? weight : 1;
            this.description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            Destination = deliveryAddress;
            deliveryfee = 50;
        }

        protected void PrintBaseDetails()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("Shipment");
            PrintBaseDetails();
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        // The old method is kept and now uses the polymorphic print method.
        public void Printallinfo()
        {
            PrintShipment();
        }

        public double Updatefee(double newDeliveryFee)
        {
            if (newDeliveryFee > 0)
                DeliveryFee = newDeliveryFee;

            return DeliveryFee;
        }

        // Overload 1: replace the current shipment weight.
        public void UpdateWeight(int newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        // Overload 2: add extra packing weight to the current weight.
        public void UpdateWeight(double extraPackingWeight)
        {
            if (extraPackingWeight > 0)
                Weight += extraPackingWeight;
        }

        public override string ToString()
        {
            return $"Tracking Code: {TrackingCode}, Weight: {Weight:0.##}, Description: {Description}, Destination: {Destination}, Estimated Cost: {EstimatedCost:0.##}";
        }
    }

    // Shipment is the Assignment 03 base class.
    // Its overrides stay virtual, so the child classes can override them again.
    internal class Shipment : Shipments
    {
        public Shipment()
            : base()
        {
        }

        public Shipment(string tracking_code)
            : base(tracking_code)
        {
        }

        public Shipment(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress)
            : base(tracking_code, weight, description, deliveryAddress)
        {
        }

        public override double EstimatedCost
        {
            get { return base.EstimatedCost; }
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }
}
