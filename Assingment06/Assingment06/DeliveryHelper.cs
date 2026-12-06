namespace Assingment06
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipments shipment)
        {
            if (shipment != null)
                shipment.PrintShipment();
        }
    }
}
