using System;

namespace Assingment06
{
    internal class DeliveryCenter
    {
        
        private Shipments[] shipments;

        public string? Centername { get; set; }
        public Driver? Driver { get; set; }

        public DeliveryCenter()
        {
            shipments = new Shipments[20];
        }

        public Shipments this[int index]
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

        public Shipments this[string trackingCode]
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

        public bool AddShipment(Shipments shipment)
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
                    shipments[i].PrintShipment();
                }
            }

            Console.WriteLine("==========================================");
        }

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

        public void FindShipment(string trackingCode)
        {
            Shipments shipment = this[trackingCode];

            if (shipment != null)
                Console.WriteLine(shipment);
            else
                Console.WriteLine($"Shipment with Tracking Code {trackingCode} not found.");
        }

        public void FIndShipment(string trackingCode)
        {
            FindShipment(trackingCode);
        }

        public void ShowAllStatuses()
        {
            Console.WriteLine($"Delivery Center: {Centername}");
            Console.WriteLine("Shipment Statuses:");
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine($"Tracking Code: {shipments[i].TrackingCode}, Status: {shipments[i].Status}");
                }
            }
        }

        public void PrintAllInsurableShipments()
        {
            Console.WriteLine($"Delivery Center: {Centername}");
            Console.WriteLine("Insurable Shipments:");
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is IInsurable insurableShipment)
                {
                    Console.WriteLine($"Tracking Code: {shipments[i].TrackingCode}, Insurance Cost: {insurableShipment.CalculateInsurance():0.##} EGP");
                }
            }
        }
    }
}
