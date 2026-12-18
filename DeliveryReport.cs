// ============================================================================
// FILE: DeliveryReport.cs
// BELONGS TO: Question 8 (Part 02 - Practical - "6. Create DeliveryReport")
//   PrintShipment(ITrackable shipment) : prints the tracking status of any shipment.
//   PrintInsurance(IInsurable shipment): prints the insurance cost of any shipment.
// It works with the INTERFACES, so it accepts any type that implements them.
// ============================================================================
using System;

namespace SmartDeliverySystem;

public static class DeliveryReport
{
    // Prints the tracking status of any shipment
    public static void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    // Prints the insurance cost of any shipment
    public static void PrintInsurance(IInsurable shipment)
    {
        string name = shipment is Shipment s ? s.ShipmentType : shipment.GetType().Name;
        Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
    }
}
