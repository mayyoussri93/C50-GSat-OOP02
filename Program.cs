using System.Runtime.Intrinsics.X86;
using System.Threading.Channels;

namespace C50_GSat_OOP02
{
    internal class Program
    {
        #region
        //Part 01 : Theoretical Questions
        //a) What is the difference between a class and a struct?
        //• Type Category: A class is a reference type, whereas a struct is a value type.
        //• Memory Storage: A class is stored on the heap, while a struct is usually stored on the stack.
        //• Copying Behavior: Copying a class shares the same object in memory, whereas copying a struct creates a completely separate copy of the data.
        //• Nullability: A class variable can hold null by default, while a struct always holds a value unless declared nullable(e.g., Shipment?).
        //• Inheritance: A class supports inheritance from other classes, whereas a struct does not support inheritance.
        //• Best Use Case: Use a struct for small, lightweight data(like DeliveryAddress), and use a class for larger objects with complex behavior..
        //b) Why are classes more suitable than structs for large applications?
        //• Memory Management: Classes are reference types, which means they are allocated on the heap and can be managed more efficiently for larger objects.
        //Structs, being value types, are allocated on the stack,
        //which can lead to performance issues when dealing with large data structures.

        #endregion

        #region
        //Q2.a) Which class is the parent class?
        //   Shipment
        //b) Which class is the child class?
        //ExpressShipment
        //c) What members are inherited by ExpressShipment?
        //ExpressShipment inherits the TrackingCode property from Shipment
        //d) Why is inheritance better than duplicating the same code in multiple classes?
        //• Code Reusability: You write common properties and methods once in the parent class instead of repeating them.
        //• Easier Maintenance: If you need to update or fix shared code, you only change it in one place(the parent class).
        #endregion

        #region
        //Part 02 : Practical
        //Smart Delivery Management System
        //1. Shipment Class

        #endregion

        #region
        //2. Create Three Shipment Types
        //StandardShipment
        //Create a class named StandardShipment that inherits from Shipment.
        //This class does not contain any additional properties.
        //Create a constructor that initializes all inherited members using constructor chaining.


        //ExpressShipment
        //        Create a class named ExpressShipment that inherits from Shipment.
        //        Add the following property:
        //Property Type
        //ExtraFee decimal
        //Requirements:
        //● ExtraFee must be greater than or equal to 0.
        //● Override the EstimatedCost property to include the extra fee.
        //Formula:
        //DeliveryFee + (Weight × 5) + ExtraFee
        //Create a constructor that initializes all inherited members and ExtraFee.


        //InternationalShipment

        //Create a class named InternationalShipment that inherits from Shipment.
        //        Add the following properties:
        //Property Type
        //DestinationCountry string
        //CustomsFee decimal
        //Requirements:
        //● DestinationCountry cannot be null, empty, or whitespace.
        //● CustomsFee must be greater than or equal to 0.
        //● Override the EstimatedCost property to include the customs fee.
        //Formula:
        //DeliveryFee + (Weight × 5) + CustomsFee
        //Create a constructor that initializes all inherited members and the new properties

        #endregion


        #region
        //3. DeliveryCenter Class
        //        Extend your DeliveryCenter class.
        //The class should contain:
        //Member Type
        //CenterName string
        //Shipments Shipment[]
        //Requirements:
        //● The center can store up to 20 shipments.
        //● The Shipment array must be private.
        //● Keep the indexers from Assignment 01.
        //● Keep the AddShipment() method from Assignment 01.
        //Add the following methods:
        //RemoveShipment
        //Searches for a shipment using its tracking code.
        //If found:
        //● Remove the shipment.
        //● Return true.
        //Otherwise:
        //● Return false.
        //PrintAllShipments
        //        void PrintAllShipments()
        //Print all stored shipments.
        //Q5. Main Method
        #endregion
        static void Main(string[] args)
        {
            static void Main(string[] args)
            {
                // 1 & 2. Create DeliveryCenter and read CenterName
                DeliveryCenter center = new DeliveryCenter();
                Console.WriteLine("Enter Delivery Center Name:");
                center.CenterName = Console.ReadLine();

                // 3 & 6. Read data and create StandardShipment
                Console.WriteLine("\n--- Enter Standard Shipment Data ---");
                StandardShipment standard = new StandardShipment(
                    ReadString("Tracking Code: "),
                    ReadString("Description: "),
                    ReadDecimal("Weight: "),
                    ReadDecimal("Delivery Fee: "),
                    ReadAddress()
                );

                // 4 & 6. Read data and create ExpressShipment
                Console.WriteLine("\n--- Enter Express Shipment Data ---");
                ExpressShipment express = new ExpressShipment(
                    ReadString("Tracking Code: "),
                    ReadString("Description: "),
                    ReadDecimal("Weight: "),
                    ReadDecimal("Delivery Fee: "),
                    ReadAddress(),
                    ReadDecimal("Extra Fee: ")
                );

                // 5 & 6. Read data and create InternationalShipment
                Console.WriteLine("\n--- Enter International Shipment Data ---");
                InternationalShipment international = new InternationalShipment(
                    ReadString("Tracking Code: "),
                    ReadString("Description: "),
                    ReadDecimal("Weight: "),
                    ReadDecimal("Delivery Fee: "),
                    ReadAddress(),
                    ReadString("Destination Country: "),
                    ReadDecimal("Customs Fee: ")
                );

                // 7. Add the shipments to the delivery center
                Console.WriteLine();
                if (center.AddShipment(standard)) Console.WriteLine("Shipment Added Successfully.");
                if (center.AddShipment(express)) Console.WriteLine("Shipment Added Successfully.");
                if (center.AddShipment(international)) Console.WriteLine("Shipment Added Successfully.");
                Console.WriteLine();

                // 8. Print all shipments
                center.PrintAllShipments();

                // 9. Search for a shipment using the existing tracking code indexer
                Console.WriteLine("\nEnter Tracking Code to Search:");
                string searchCode = Console.ReadLine();
                Shipment found = center[searchCode];
                if (found != null)
                {
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                // 10. Remove one shipment using its tracking code
                Console.WriteLine("\nEnter Tracking Code to Remove:");
                string removeCode = Console.ReadLine();
                if (center.RemoveShipment(removeCode))
                {
                    Console.WriteLine("\nShipment Removed Successfully.\n");
                }
                else
                {
                    Console.WriteLine("\nShipment Not Found.\n");
                }

                // 11. Print the remaining shipments
                Console.WriteLine("==========================================");
                Console.WriteLine("Remaining Shipments");
                center.PrintAllShipments();
            }

            static string ReadString(string prompt)
            {
                Console.Write(prompt);
                return Console.ReadLine();
            }

            static decimal ReadDecimal(string prompt)
            {
                Console.Write(prompt);
                return decimal.Parse(Console.ReadLine());
            }

            static DeliveryAddress ReadAddress()
            {
                Console.Write("City: ");
                string city = Console.ReadLine();
                Console.Write("Street: ");
                string street = Console.ReadLine();
                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());
                return new DeliveryAddress(city, street, building);
            }
        }
    }
}
