using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal class deliveryCenter
    {
        public string? Centername { get; set; }

        private Shipments[]? shipments
        {
            get
            ; set; }
        public deliveryCenter()
        {
            shipments = new Shipments[20];
        }
        public Shipments  this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length && shipments is not null)
                    return shipments[index];

                return default;
            }

            set
            {
                if (index >= 0 && index < shipments.Length && shipments is not null)
                    shipments[index] = value;
            }
        }

        public Shipments this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return default;
            }
        }
        public bool AddShipment(Shipments shipment)
        { 
            for (int i = 0; i < shipments.Length; i++)
            {
               
                    shipments[i] = shipment;
                    return true;
                
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = default;
                    return true;
                }
            }
            return false;
        }

       

        
        public void DisplayShipments(string trackingCode)
        {
            Console.WriteLine($"Delivery Center: {Centername}");
            Console.WriteLine("Shipments:");
            if (shipments == null || shipments.Length == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }
            else
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        Console.WriteLine($"Tracking Code: {shipments[i].TrackingCode}, Description: {shipments[i].Description}, Weight: {shipments[i].Weight}, Estimated Cost: {shipments[i].EstimatedCost}");
                    }
                }
            }
        }

        public void FIndShipment(string trackingCode)
        {
            if (shipments == null || shipments.Length == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    Console.WriteLine($"Tracking Code: {shipments[i].TrackingCode}, Description: {shipments[i].Description}, Weight: {shipments[i].Weight}, Estimated Cost: {shipments[i].EstimatedCost}");
                    return;
                }
            }
            Console.WriteLine($"Shipment with Tracking Code {trackingCode} not found.");
        }

    }
}
