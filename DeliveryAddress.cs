// ============================================================================
// FILE: DeliveryAddress.cs
// BELONGS TO: Question 3 (Part 02 - Practical - "1. Convert Shipment into an Abstract Class")
//             -> it is the type of Shipment.Destination
// Same file as Assignment 03 (unchanged). Still a struct (value object).
// ============================================================================
namespace SmartDeliverySystem;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}
