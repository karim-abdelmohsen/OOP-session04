// ============================================================================
// FILE: IInsurable.cs
// BELONGS TO: Question 7 (Part 02 - Practical - "5. Create IInsurable")
// Question: An interface containing:  decimal CalculateInsurance();
//             StandardShipment      -> 5% of EstimatedCost
//             ExpressShipment       -> 8% of EstimatedCost
//             InternationalShipment -> 12% of EstimatedCost
// ============================================================================
namespace SmartDeliverySystem;

public interface IInsurable
{
    decimal CalculateInsurance();
}
