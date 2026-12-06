using System;

namespace Assingment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // =========================
            // Part 01 - Theoretical Questions
            // =========================

            //Q1 a- abstraction is like making a blueprint for all the classes that will inherit from the abstract class 

            // b- becuase its like making a contract between delevpoers that constrain them to a specific rules and impelementation 



            //Q2 a - abstraction is a blue print for common functionality between common classes or related classes interface is contract between classes  that doesn't have to be common in a thing 
            // b - abstraction when we have a group of classes related to each other like employee and full time employee interface could have nothing in common but its a contract to forec you for specific impleemntaion like camera and o=phone and smart phone 
            //  c - c# doesn't allow multiple inheritance from abstract classes but allows multiple inheritance from interfaces


            StandardShipment Ship1 = new StandardShipment("ST123", 10, "Books", new DeliveryAddress("123 Main St", "Cairo", 15 ), "Ready for Pickup");
            ExpressShipment Ship2 = new ExpressShipment("XX999", 15, "Coffe machine", new DeliveryAddress("Damietta", "El-Aaser", 57), 45, "On the way");
            InternationalShipment Ship3 = new InternationalShipment("dfg77",35,"PC",new DeliveryAddress("new york", "queens street", 100),500,"USA","Completed");

            DeliveryCenter Dc = new DeliveryCenter();
            Dc.AddShipment(Ship1);
            Dc.AddShipment(Ship2);
            Dc.AddShipment(Ship3);
            Dc.Centername = "Cairo Center";
            Dc.PrintAllShipments();




            //DeliveryReport deliveryReport = new DeliveryReport();
            //deliveryReport.CalculateInsurance(IInsurable[] s);
            //deliveryReport.PrintShipments(ITrackable[] t);




        }
    }
}
