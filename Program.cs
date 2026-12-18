using System;

namespace SmartDeliverySystem;

internal class Program
{
    static void Main(string[] args)
    {
        #region Question(1)
        /* Part 01 - Question 1: Abstraction
           a) What is Abstraction in Object-Oriented Programming?
           b) Why is abstraction considered one of the four pillars of OOP?
        */

        // a) Abstraction means showing only the ESSENTIAL features of an object (WHAT it does) and
        //    hiding the implementation details (HOW it does it). In C# it is done with abstract
        //    classes and interfaces. Example: DeliveryCenter just calls shipment.PrintShipment() without
        //    knowing how each shipment type prints itself or calculates its cost.
        //
        // b) Because it is one of the four pillars (Encapsulation, Inheritance, Polymorphism, Abstraction):
        //    1- It reduces complexity: users of a class only deal with a simple contract.
        //    2- It gives loose coupling: code depends on the abstraction (Shipment, ITrackable), not on
        //       the concrete classes, so implementations can change without breaking the users.
        //    3- It makes the system easy to extend: a new shipment type is added by implementing the
        //       abstract members, without changing the existing code.
        //    4- It enables polymorphism and makes code easier to maintain and reuse.
        #endregion
    }
}
