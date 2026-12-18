// ============================================================================
// FILE: Shipment.cs
// BELONGS TO:
//   Question 3 (Part 02 - Practical - "1. Convert Shipment into an Abstract Class")
//       TrackingCode, Description, Weight, DeliveryFee, Destination - validation rules kept.
//   Question 4 (Part 02 - Practical - "2. Create Abstract Members")
//       abstract decimal EstimatedCost   and   abstract void PrintShipment()
// Everything else from Assignment 03 is kept (UpdateWeight overloads, UpdateDeliveryFee...).
// ============================================================================
using System;

namespace SmartDeliverySystem;

// Question 3: Shipment is now an ABSTRACT class (it can not be instantiated with new Shipment(...))
public abstract class Shipment
{
    // Private fields (start with valid default values)
    private string _trackingCode = "UNKNOWN";
    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;

    // TrackingCode: read-only from outside the class
    public string TrackingCode
    {
        get { return _trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
    }

    // Description: read/write with validation
    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    // Weight: read/write with validation (must be > 0)
    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    // DeliveryFee: public getter, private setter (must be > 0)
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    // Destination: the shipment owns its address (composition, from Assignment 03)
    public DeliveryAddress Destination { get; set; }

    // ---------------- Question 4: Abstract members ----------------

    // Each shipment type calculates its own estimated cost
    public abstract decimal EstimatedCost { get; }

    // Each shipment type prints its own information
    public abstract void PrintShipment();

    // ---------------- Kept from Assignment 03 ----------------

    // Title of the shipment type (used when printing)
    public virtual string ShipmentType
    {
        get { return "Shipment"; }
    }

    // Constructors are protected: only the child classes can call them with base(...)
    protected Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = new DeliveryAddress(destination.City, destination.Street, destination.BuildingNumber);
    }

    // Updates the fee only when newFee > 0
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    // Method overloading (Assignment 03)
    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight > 0 && extraPackingWeight >= 0)
            Weight = newWeight + extraPackingWeight;
    }

    // ---------------- Printing helpers for the child classes ----------------

    // Prints: Tracking Code, Description, Weight, Delivery Fee
    protected void PrintBaseFields(int labelWidth = 14)
    {
        PrintField("Tracking Code", TrackingCode, labelWidth);
        PrintField("Description", Description, labelWidth);
        PrintField("Weight", $"{Weight} KG", labelWidth);
        PrintField("Delivery Fee", $"{DeliveryFee} EGP", labelWidth);
    }

    protected void PrintField(string label, object value, int labelWidth = 14)
    {
        Console.WriteLine($"{label.PadRight(labelWidth)}: {value}");
    }
}
