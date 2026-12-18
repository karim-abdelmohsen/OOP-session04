// ============================================================================
// FILE: Driver.cs
// BELONGS TO: Assignment 03 (Aggregation) - kept as is, because Assignment 04 says
//             "nothing that already works should be removed".
// Used by: DeliveryCenter.cs (Driver property)
// ============================================================================
namespace SmartDeliverySystem;

public class Driver
{
    private string _fullName = "Unknown";
    private string _phoneNumber = "Unknown";

    public int DriverId { get; }

    public string FullName
    {
        get { return _fullName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _fullName = value;
        }
    }

    public string PhoneNumber
    {
        get { return _phoneNumber; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _phoneNumber = value;
        }
    }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
