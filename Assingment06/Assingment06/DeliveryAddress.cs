using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    public struct DeliveryAddress
    {
        public string? City { get; set; }
        public string? Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingnum)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingnum;

        }

        public void GetFullAddress()
        {
            Console.WriteLine($"Address: {City} Street :{Street} Building number :{BuildingNumber}");
        }

        public override string ToString()
        {
            return $"Address: {City} Street :{Street} Building number :{BuildingNumber}";
        }

        
    }
}
