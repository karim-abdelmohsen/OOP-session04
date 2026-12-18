// ============================================================================
// FILE: ITrackable.cs
// BELONGS TO: Question 6 (Part 02 - Practical - "4. Create ITrackable")
// Question: An interface containing:  string GetTrackingStatus();
//           Every shipment type implements this interface. Example outputs:
//             Shipment SH001 is Ready.
//             Shipment SH002 is Out for Delivery.
//             Shipment SH003 has been Delivered.
// ============================================================================
namespace SmartDeliverySystem;

public interface ITrackable
{
    string GetTrackingStatus();
}
