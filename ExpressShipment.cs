// ============================================================================
// FILE: ExpressShipment.cs
// BELONGS TO:
//   Question 5 (Part 02 - Practical - "3. Update All Shipment Types")
//       inherits from the abstract Shipment: EstimatedCost = DeliveryFee + (Weight x 5) + ExtraFee
//   Question 6 (ITrackable)  : GetTrackingStatus()
//   Question 7 (IInsurable)  : CalculateInsurance() = 8% of EstimatedCost
// ============================================================================
using System;

namespace SmartDeliverySystem;

public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    private decimal _extraFee;

    // ExtraFee must be >= 0 (invalid value -> keep the previous valid value)
    public decimal ExtraFee
    {
        get { return _extraFee; }
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public override string ShipmentType
    {
        get { return "Express Shipment"; }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    // Question 5: its own calculation
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + ExtraFee; }
    }

    // Question 5: its own output
    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields();
        PrintField("Extra Fee", $"{ExtraFee} EGP");
        PrintField("Estimated Cost", $"{EstimatedCost} EGP");
    }

    // Question 6: ITrackable
    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Out for Delivery.";
    }

    // Question 7: IInsurable (8%)
    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }
}
