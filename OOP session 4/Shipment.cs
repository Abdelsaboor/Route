namespace OOP_session_4;

public abstract class Shipment
{
    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;

    public string TrackingCode { get; }

    public string Description
    {
        get => _description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Address { get; set; }

    public DeliveryAddress Destination
    {
        get => Address;
        set => Address = value;
    }

    public abstract decimal EstimatedCost { get; }

    protected Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, default)
    {
    }

    protected Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress address)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Tracking code cannot be empty.", nameof(trackingCode));

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Address = address;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight > 0 && extraPackingWeight >= 0)
            Weight = newWeight + extraPackingWeight;
    }

    public abstract void PrintShipment();
}
