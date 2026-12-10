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

                /* Q1 -a- it copy the the value of the old variable to the new one 
                 * 
                 *   c- copying by the value makes a new object with the same values of the old one and copying by ref is making the new object point to the data of the old object in the heap so changing a value of one of them makes the other one change too


                Q2 - a- shallow copy is copying the old object data from the surface leaving the chance of changing of the two obj to happen 
                    b- deep copy is copying the old obj data independently and making a new copy of them in the new obj 
                    c - both obj point to the same ref so the change in one of them makes the other change too
                    d - the new obj has its own copy of the data so changing in them doesn't affect the other 
                    e - when we have a class contains anthoer class as a prop avoiding the unwanted  change in data 

                Q3 - a- static feild is a property that can be accessed in the class it self without the need to create a new obj 
                    b- static method is a method that can be accessed in the class it self without the need to create a new obj 
                    c- static constructor is a constructor that can be accessed in the class it self without the need to create a new obj 
                    d- static class is a class that can be accessed in the class it self without the need to create a new obj and we can't make an obj from a static class 

                Q4 - a- extention method is a method needed to be added to the program and most likely its implemented by anthor developer that doesn't have the access of the orignal code so he makes a static class and a static method to he can extent and get whats needed
                    b - this 
                    c - the static class and the static method
                    d -  yes it can 


                 Q5 - a - partial class is a class that have the key word partial in it so we can split the class into several files  that make it more organazied 
                    b- to organize the code and make it easy  to read and understand 
                    c - partial method is a method that can be declared in one line and later implement it 
                      d-   if the method is not implemented the compiler will  remove the call for it 
   

            */
            

            Shipments ship1 = new Shipments("123456", 10.5, "Electronics", new DeliveryAddress("123 Main St", "New York", 010001));
            Shipments ship2 = new Shipments(null!);

            ship2.CopyShipment(ship1 , ship2);
            ship2.PrintShipment();

            Console.WriteLine("#######################################################################");



            //=============================================================================================================================================


            Shipments ship3 = ship1.ShallowCopy();
            ship3.PrintShipment();
            Console.WriteLine("#######################################################################");
            ship1.PrintShipment();

            ship3.Destination.City = "LA";
            Console.WriteLine("#######################################################################");

            Console.WriteLine($"Ship1 Destination: {ship1.Destination.City}");
            Console.WriteLine($"Ship3 Destination: {ship3.Destination.City}");
            Console.WriteLine("#######################################################################");


            //==============================================================================================================================================

            Shipments ship4 = ship1.DeepCopy();
            ship4.PrintShipment();
            Console.WriteLine("#######################################################################");
            ship1.PrintShipment();

            ship4.Destination.City = "Chicago";
            Console.WriteLine("#######################################################################");

            Console.WriteLine($"Ship1 Destination: {ship1.Destination.City}");
            Console.WriteLine($"Ship4 Destination: {ship4.Destination.City}");
            Console.WriteLine("#######################################################################");



            //=============================================================================================================================================


            Console.WriteLine(Shipments.shipmentscount);


            Console.WriteLine("=======================================================================================");


            //==============================================================================================================================================


            Shipments.gettotalshipments();

            Console.WriteLine("=======================================================================================");


            //=================================================================================================================================================


            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine("=================================================================");

            //=================================================================================================================================================


            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(ship1.GetSummary());

            DeliveryUtilities.PrintSeparator();

            //=================================================================================================================================================

        }
    }
}
