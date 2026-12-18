// ============================================================================
// FILE: StandardShipment.cs
// BELONGS TO:
//   Question 5 (Part 02 - Practical - "3. Update All Shipment Types")
//       inherits from the abstract Shipment and implements EstimatedCost + PrintShipment()
//   Question 6 (ITrackable)  : GetTrackingStatus()
//   Question 7 (IInsurable)  : CalculateInsurance() = 5% of EstimatedCost
// ============================================================================
using System;

namespace SmartDeliverySystem;

public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public override string ShipmentType
    {
        get { return "Standard Shipment"; }
    }

    public StandardShipment(string trackingCode)
        : base(trackingCode)
    {
    }

    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    // Question 5: its own calculation -> DeliveryFee + (Weight x 5)
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    // Question 5: its own output
    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields();
        PrintField("Estimated Cost", $"{EstimatedCost} EGP");
    }

    // Question 6: ITrackable
    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Ready.";
    }

    // Question 7: IInsurable (5%)
    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}
