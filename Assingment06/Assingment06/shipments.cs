using System;

namespace Assingment06
{
    internal abstract class Shipments : ITrackable, IInsurable
    {

        public string Status { get; set; } = "Unknown";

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

        public abstract double EstimatedCost
        {
            get;
        }

        public Shipments()
            : this("Unknown", 1, "Unknown", new DeliveryAddress("unknown", "unknown", 0) , "Unknown")
        {
        }

        public Shipments(string tracking_code)
            : this(tracking_code, 1, "Unknown", new DeliveryAddress("unknown", "unknown", 0) , "Unknown")
        {
        }

        public Shipments(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress , string status)
        {
            trackingcode = string.IsNullOrWhiteSpace(tracking_code) ? "Unknown" : tracking_code;
            _weight = weight > 0 ? weight : 1;
            this.description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            Destination = deliveryAddress;
            Status = status;
            deliveryfee = 50;
        }

        public Shipments(string tracking_code, double weight, string description, DeliveryAddress deliveryAddress, string status, object status1) : this(tracking_code, weight, description, deliveryAddress, status)
        {
        }

        protected void PrintBaseDetails()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
            Console.WriteLine($"Status        : {Status}");

        }

        public abstract void PrintShipment();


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

        public void UpdateStatus(string status)
        {

      
            Status = status;
        
         }

        public virtual decimal CalculateInsurance()
        {
            throw new NotImplementedException();
        }
    }


}
