using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal class DeliveryReport 
    {
       public void PrintShipments ( ITrackable[] t)
        {
            foreach (var shipment in t)
            {
                if (shipment != null)
                {
                    Console.WriteLine(shipment.Status);
                }
            }
        }
        public decimal CalculateInsurance(IInsurable[] i)
        {
            decimal totalInsurance = 0;
            foreach (var shipment in i)
            {
                if (shipment != null)
                {
                    totalInsurance += shipment.CalculateInsurance();
                }
            }
            return totalInsurance;
        }
    }
}
