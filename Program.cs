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

        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
