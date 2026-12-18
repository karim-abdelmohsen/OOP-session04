// ============================================================================
// FILE: PriorityInternationalShipment.cs
// BELONGS TO: Assignment 03 (Sealed Method) - kept as is.
// It inherits everything (including ITrackable and IInsurable) from InternationalShipment.
// ============================================================================
using System;

namespace SmartDeliverySystem;

public class PriorityInternationalShipment : InternationalShipment
{
    public override string ShipmentType
    {
        get { return "Priority International Shipment"; }
    }

    public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
    {
    }

    // SEALED METHOD: can not be overridden again by classes that inherit from this one
    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("--- Priority Customs Report (fast-track clearance) ---");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
    }
}
