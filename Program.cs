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
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
