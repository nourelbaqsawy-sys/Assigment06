using System;

namespace Assingment06
{

    internal partial class  Shipments : ICloneable
    {

        public static int shipmentscount;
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
            shipmentscount++;

        }

        public Shipments(string tracking_code)
            : this(tracking_code, 1, "Unknown", new DeliveryAddress("unknown", "unknown", 0))
        {
            shipmentscount++;

        }

        public Shipments(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress)
        {
            trackingcode = string.IsNullOrWhiteSpace(tracking_code) ? "Unknown" : tracking_code;
            _weight = weight > 0 ? weight : 1;
            this.description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            Destination = deliveryAddress;
            deliveryfee = 50;
            shipmentscount++;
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

        public void UpdateWeight(int newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(double extraPackingWeight)
        {
            if (extraPackingWeight > 0)
                Weight += extraPackingWeight;
        }

        public override string ToString()
        {
            return $"Tracking Code: {TrackingCode}, Weight: {Weight:0.##}, Description: {Description}, Destination: {Destination}, Estimated Cost: {EstimatedCost:0.##}";
        }

        public void CopyShipment (Shipments shipment1 , Shipments shipment2)
        {
            shipment2 = shipment1; 
        }

        public Shipments ShallowCopy ()
        {
            return (Shipments)this.MemberwiseClone();

        }

        public object Clone()
        {
            throw new NotImplementedException();
        }

        public Shipments DeepCopy ()
        {
            Shipments shipment = (Shipments)this.MemberwiseClone();
            Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return shipment;
        }
         static Shipments()
        {
            Console.WriteLine("Shipments initialized.");
            shipmentscount++;
        }

        public static void gettotalshipments ()
        {
            Console.WriteLine($"the total shipments now is {shipmentscount}");
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
