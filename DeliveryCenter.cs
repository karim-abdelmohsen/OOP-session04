// ============================================================================
// FILE: DeliveryCenter.cs
// BELONGS TO: Question 9 (Part 02 - Practical - "7. Update DeliveryCenter")
// Question: Reuse the existing DeliveryCenter. Add void PrintTrackingStatuses() - it loops
//           through all shipments and prints their tracking status using the ITrackable interface.
// Everything from Assignment 03 is kept (array, indexers, AddShipment, RemoveShipment,
// PrintAllShipments, Driver).
// ============================================================================
#nullable enable
using System;

namespace SmartDeliverySystem;

public class DeliveryCenter
{
    private const int Capacity = 20;

    // The shipments array must be private (an empty slot = null)
    private Shipment?[] _shipments = new Shipment?[Capacity];
    private string _centerName = "Unnamed Center";

    public string CenterName
    {
        get { return _centerName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _centerName = value;
        }
    }

    // Aggregation (Assignment 03): the Driver exists independently of the center
    public Driver? Driver { get; set; }

    public DeliveryCenter() : this("Unnamed Center")
    {
    }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // Integer indexer
    public Shipment? this[int index]
    {
        get
        {
            if (index >= 0 && index < _shipments.Length)
                return _shipments[index];
            return null;
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }

    // String indexer
    public Shipment? this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                    return _shipments[i];
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    // Dynamic binding: each shipment prints itself (Assignment 03)
    public void PrintAllShipments()
    {
        Console.WriteLine(new string('=', 42));
        Console.WriteLine("Delivery Center");
        Console.WriteLine(new string('=', 42));
        Console.WriteLine();

        if (Driver != null)
        {
            Console.WriteLine("Driver : " + Driver.FullName);
            Console.WriteLine();
        }

        bool any = false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            Shipment? shipment = _shipments[i];
            if (shipment == null)
                continue;

            any = true;
            shipment.PrintShipment();
            Console.WriteLine();
            Console.WriteLine(new string('-', 42));
            Console.WriteLine();
        }

        if (!any)
            Console.WriteLine("No shipments.");

        Console.WriteLine(new string('=', 42));
    }

    // Question 9: loops through all shipments and prints their tracking status
    // using the ITrackable interface (interface polymorphism).
    public void PrintTrackingStatuses()
    {
        bool any = false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] is ITrackable trackable)
            {
                any = true;
                Console.WriteLine(trackable.GetTrackingStatus());
            }
        }

        if (!any)
            Console.WriteLine("No shipments.");
    }
}
