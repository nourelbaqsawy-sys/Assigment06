using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal static class shipmentExtention
    {
        public static string GetSummary(this Shipments shipment)
        {
            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipments shipment)
        {
            return shipment.GetTrackingStatus() == "Delivered";
        }
    }
}
