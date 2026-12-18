// ============================================================================
// FILE: CompletedShipment.cs
// BELONGS TO: Assignment 03 (Sealed Class) - kept as is, updated for Assignment 04:
//   Question 5 : since Shipment is abstract it must implement EstimatedCost + PrintShipment()
//   Question 6 : ITrackable  (a completed shipment has been Delivered)
//   Question 7 : IInsurable  (0, because it is already delivered)
// ============================================================================
using System;

namespace SmartDeliverySystem;

public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
{
    public override string ShipmentType
    {
        get { return "Completed Shipment"; }
    }

    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields();
        PrintField("Estimated Cost", $"{EstimatedCost} EGP");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Delivered.";
    }

    public decimal CalculateInsurance()
    {
        return 0m;
    }
}
