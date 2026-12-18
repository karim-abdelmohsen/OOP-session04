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
        #region Question(2)
        /* Part 01 - Question 2: Abstract Classes vs. Interfaces
           a) What is the difference between an Abstract Class and an Interface?
           b) When would you choose an Interface instead of an Abstract Class?
           c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
        */

        // a) Abstract class vs Interface:
        //    - Abstract class: can contain fields, constructors, properties and methods WITH implementation
        //      together with abstract members, and access modifiers. It represents a common base ("is-a")
        //      that shares state and code (e.g. Shipment). A class can inherit from only ONE.
        //    - Interface: a pure contract (member signatures only: no fields, no constructors). The
        //      members are public and the implementing class must provide them. It represents a
        //      capability ("can-do") like ITrackable. A class can implement MANY interfaces.
        //
        // b) Choose an Interface when:
        //    1- Unrelated classes must share the same capability (e.g. a Shipment and a Vehicle can both
        //       be ITrackable).
        //    2- A class needs more than one contract (multiple inheritance of behavior).
        //    3- There is no shared code or state to put in a base class, only a contract.
        //    4- You want loose coupling and easy testing.
        //
        // c) - NO: C# does not support multiple class inheritance, so a class can inherit from only one
        //      class (abstract or not).
        //    - YES: a class can implement multiple interfaces, e.g.
        //      public class StandardShipment : Shipment, ITrackable, IInsurable
        #endregion
        #region Question(3)
        /* Part 02 - Practical - 1. Convert Shipment into an Abstract Class
           Change the Shipment class into an abstract class. It should still contain, with all
           validation rules kept: TrackingCode (string), Description (string), Weight (decimal),
           DeliveryFee (decimal), Destination (DeliveryAddress).
        */
        Console.WriteLine("--- Question 3: Abstract Shipment ---");
        // An abstract class can NOT be instantiated, so this line would not compile (error CS0144):
        // Shipment wrong = new Shipment("SH-000");

        // But a Shipment variable can hold any child object:
        Shipment q3Shipment = new StandardShipment("SH-100", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
        q3Shipment.Weight = -5;               // invalid -> ignored (validation kept)
        q3Shipment.Description = "   ";       // invalid -> ignored
        Console.WriteLine($"{q3Shipment.TrackingCode} | {q3Shipment.Description} | {q3Shipment.Weight} KG | {q3Shipment.DeliveryFee} EGP | {q3Shipment.Destination.GetFullAddress()}");
        #endregion
        #region Question(4)
        /* Part 02 - Practical - 2. Create Abstract Members
           Inside Shipment, add:
             - an abstract property: decimal EstimatedCost  (each type calculates its own estimated cost)
             - an abstract method:   void PrintShipment()   (each type prints its own information)
        */
        Console.WriteLine("\n--- Question 4: Abstract Members ---");
        Shipment q4Shipment = new ExpressShipment("SH-200", "Phone", 2, 60, new DeliveryAddress("Cairo", "Tahrir Street", 15), 30);
        // The abstract members are called through the Shipment reference, and the Express version runs:
        Console.WriteLine("EstimatedCost = " + q4Shipment.EstimatedCost + " EGP");
        q4Shipment.PrintShipment();
        #endregion
        #region Question(5)
        /* Part 02 - Practical - 3. Update All Shipment Types
           StandardShipment, ExpressShipment, and InternationalShipment each inherit from the abstract
           Shipment class and implement EstimatedCost and PrintShipment() using their own calculation
           and output.
        */
        Console.WriteLine("\n--- Question 5: Update All Shipment Types ---");
        DeliveryAddress q5Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        Shipment[] q5Shipments =
        {
            new StandardShipment("SH001", "Laptop", 3, 80, q5Address),                          // 80 + 3x5 = 95
            new ExpressShipment("SH002", "Mobile Phone", 2, 60, q5Address, 30),                 // 60 + 2x5 + 30 = 100
            new InternationalShipment("SH003", "Television", 8, 120, q5Address, "Germany", 100) // 120 + 8x5 + 100 = 260
        };
        foreach (Shipment item in q5Shipments)
        {
            item.PrintShipment();
            Console.WriteLine();
        }
        #endregion
        #region Question(6)
        /* Part 02 - Practical - 4. Create ITrackable
           An interface containing: string GetTrackingStatus();
           Every shipment type implements this interface. Example outputs:
             Shipment SH001 is Ready.
             Shipment SH002 is Out for Delivery.
             Shipment SH003 has been Delivered.
        */
        Console.WriteLine("--- Question 6: ITrackable ---");
        DeliveryAddress q6Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        ITrackable q6Standard = new StandardShipment("SH001", "Laptop", 3, 80, q6Address);
        ITrackable q6Express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, q6Address, 30);
        ITrackable q6Intl = new InternationalShipment("SH003", "Television", 8, 120, q6Address, "Germany", 100);
        Console.WriteLine(q6Standard.GetTrackingStatus());
        Console.WriteLine(q6Express.GetTrackingStatus());
        Console.WriteLine(q6Intl.GetTrackingStatus());
        #endregion
        #region Question(7)
        /* Part 02 - Practical - 5. Create IInsurable
           An interface containing: decimal CalculateInsurance();
             StandardShipment      -> 5% of EstimatedCost
             ExpressShipment       -> 8% of EstimatedCost
             InternationalShipment -> 12% of EstimatedCost
        */
        Console.WriteLine("\n--- Question 7: IInsurable ---");
        DeliveryAddress q7Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        IInsurable q7Standard = new StandardShipment("SH001", "Laptop", 3, 80, q7Address);
        IInsurable q7Express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, q7Address, 30);
        IInsurable q7Intl = new InternationalShipment("SH003", "Television", 8, 120, q7Address, "Germany", 100);
        Console.WriteLine("Standard      : " + q7Standard.CalculateInsurance().ToString("F2") + " EGP");   // 4.75
        Console.WriteLine("Express       : " + q7Express.CalculateInsurance().ToString("F2") + " EGP");    // 8.00
        Console.WriteLine("International : " + q7Intl.CalculateInsurance().ToString("F2") + " EGP");      // 31.20
        #endregion
        #region Question(8)
        /* Part 02 - Practical - 6. Create DeliveryReport
           PrintShipment(ITrackable shipment)  : prints the tracking status of any shipment.
           PrintInsurance(IInsurable shipment) : prints the insurance cost of any shipment.
        */
        Console.WriteLine("\n--- Question 8: DeliveryReport ---");
        StandardShipment q8Standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
        DeliveryReport.PrintShipment(q8Standard);    // accepts any ITrackable
        DeliveryReport.PrintInsurance(q8Standard);   // accepts any IInsurable
        #endregion
        #region Question(9)
        /* Part 02 - Practical - 7. Update DeliveryCenter
           Reuse the existing DeliveryCenter. Add void PrintTrackingStatuses() - it loops through all
           shipments and prints their tracking status using the ITrackable interface.
        */
        Console.WriteLine("\n--- Question 9: DeliveryCenter.PrintTrackingStatuses() ---");
        DeliveryCenter q9Center = new DeliveryCenter("Demo Center");
        DeliveryAddress q9Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        q9Center.AddShipment(new StandardShipment("SH001", "Laptop", 3, 80, q9Address));
        q9Center.AddShipment(new ExpressShipment("SH002", "Mobile Phone", 2, 60, q9Address, 30));
        q9Center.AddShipment(new InternationalShipment("SH003", "Television", 8, 120, q9Address, "Germany", 100));
        q9Center.PrintTrackingStatuses();
        #endregion

        #region Question(10)
        /* Part 02 - Practical - 8. Main() Checklist
           a. Create one StandardShipment.
           b. Create one ExpressShipment.
           c. Create one InternationalShipment.
           d. Add all shipments to the DeliveryCenter.
           e. Print all shipment details.
           f. Print the tracking status of every shipment.
           g. Print the insurance cost of every shipment.
           h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.
           i. Store the shipment objects in an IInsurable[] array and print their insurance values.
        */
        Console.WriteLine("\n================ Smart Delivery Management System ================\n");

        // a) + b) + c) Create the three shipments
        StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
        ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Alexandria", "Corniche Street", 7), 30);
        InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Hauptstrasse", 42), "Germany", 100);

        // d) Add all shipments to the DeliveryCenter
        DeliveryCenter center = new DeliveryCenter("Cairo Center");
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // e) Print all shipment details
        center.PrintAllShipments();

        // f) Print the tracking status of every shipment
        Console.WriteLine("Tracking Status");
        Console.WriteLine();
        DeliveryReport.PrintShipment(standard);
        DeliveryReport.PrintShipment(express);
        DeliveryReport.PrintShipment(international);
        Console.WriteLine();
        Console.WriteLine(new string('=', 42));

        // g) Print the insurance cost of every shipment
        Console.WriteLine("Insurance");
        Console.WriteLine();
        DeliveryReport.PrintInsurance(standard);
        DeliveryReport.PrintInsurance(express);
        DeliveryReport.PrintInsurance(international);
        Console.WriteLine();
        Console.WriteLine(new string('=', 42));

        // h) ITrackable[] array (interface polymorphism)
        Console.WriteLine("ITrackable[] Tracking Statuses");
        Console.WriteLine();
        ITrackable[] trackables = { standard, express, international };
        foreach (ITrackable trackable in trackables)
        {
            Console.WriteLine(trackable.GetTrackingStatus());
        }
        Console.WriteLine();
        Console.WriteLine(new string('=', 42));

        // i) IInsurable[] array (interface polymorphism)
        Console.WriteLine("IInsurable[] Insurance Values");
        Console.WriteLine();
        IInsurable[] insurables = { standard, express, international };
        foreach (IInsurable insurable in insurables)
        {
            Console.WriteLine($"{insurable.CalculateInsurance():F2} EGP");
        }
        Console.WriteLine();
        Console.WriteLine(new string('=', 42));
        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        #endregion
    }
}
