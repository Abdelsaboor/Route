namespace OOP_session_4;

public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress address)
        : base(trackingCode, description, weight, deliveryFee, address)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment\n");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Ready.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}
