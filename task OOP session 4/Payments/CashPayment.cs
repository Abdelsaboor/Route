namespace TaskOopSession4.Payments;

public class CashPayment : PaymentMethod
{
    public CashPayment(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine($"Paying {Amount} in Cash");
    }
}
