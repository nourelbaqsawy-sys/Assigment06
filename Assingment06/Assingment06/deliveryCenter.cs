using System;

namespace Assingment06
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;

        public string? Centername { get; set; }
        public Driver? Driver { get; set; }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null!;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return null!;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        // Compatibility overload for old code that stores shipments using the Shipments type.
        // It accepts objects that are really Shipment instances.
        public bool AddShipment(Shipments shipment)
        {
            if (shipment is Shipment validShipment)
                return AddShipment(validShipment);

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null!;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            if (Driver != null)
                Console.WriteLine($"Driver : {Driver.FullName}");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    // Dynamic binding: the correct override runs for this shipment object.
                    shipments[i].PrintShipment();
                }
            }

            Console.WriteLine("==========================================");
        }

        // Kept from Assignment 02.
        public void DisplayShipments(string trackingCode)
        {
            Console.WriteLine($"Delivery Center: {Centername}");
            Console.WriteLine("Shipments:");

            bool found = false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    Console.WriteLine(shipments[i]);
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine($"Shipment with Tracking Code {trackingCode} not found.");
        }

        // Correctly spelled version plus the old method name below.
        public void FindShipment(string trackingCode)
        {
            Shipment shipment = this[trackingCode];

            if (shipment != null)
                Console.WriteLine(shipment);
            else
                Console.WriteLine($"Shipment with Tracking Code {trackingCode} not found.");
        }

        public void FIndShipment(string trackingCode)
        {
            FindShipment(trackingCode);
        }
    }

    // Old class name kept for code that used deliveryCenter.
    internal class deliveryCenter : DeliveryCenter
    {
        public deliveryCenter()
            : base()
        {
        }
    }
}
