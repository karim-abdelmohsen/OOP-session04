// ============================================================================
// FILE: InternationalShipment.cs
// BELONGS TO:
//   Question 5 (Part 02 - Practical - "3. Update All Shipment Types")
//       inherits from the abstract Shipment: EstimatedCost = DeliveryFee + (Weight x 5) + CustomsFee
//   Question 6 (ITrackable)  : GetTrackingStatus()
//   Question 7 (IInsurable)  : CalculateInsurance() = 12% of EstimatedCost
// Kept from Assignment 03: virtual GenerateCustomsReport() (sealed in PriorityInternationalShipment.cs)
// ============================================================================
using System;

namespace SmartDeliverySystem;

public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    private string _destinationCountry = "Unknown";
    private decimal _customsFee;

    // DestinationCountry cannot be null, empty, or whitespace
    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    // CustomsFee must be >= 0
    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public override string ShipmentType
    {
        get { return "International Shipment"; }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    // Question 5: its own calculation
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + CustomsFee; }
    }

    // Question 5: its own output
    public override void PrintShipment()
    {
        const int width = 20;
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields(width);
        PrintField("Destination Country", DestinationCountry, width);
        PrintField("Customs Fee", $"{CustomsFee} EGP", width);
        PrintField("Estimated Cost", $"{EstimatedCost} EGP", width);
    }

    // Question 6: ITrackable
    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Delivered.";
    }

    // Question 7: IInsurable (12%)
    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }

    // Kept from Assignment 03 (virtual method)
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("--- Customs Report ---");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
    }
}
