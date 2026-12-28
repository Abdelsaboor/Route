namespace OOP_session_4;

public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
{
    public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public CompletedShipment(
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
        Console.WriteLine("Completed Shipment\n");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Completed.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}
