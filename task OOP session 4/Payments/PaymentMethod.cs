namespace TaskOopSession4.Payments;

public abstract class PaymentMethod
{
    public decimal Amount { get; }

    protected PaymentMethod(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        Amount = amount;
    }

    public abstract void Pay();

    public void PrintReceipt()
    {
        Console.WriteLine($"    Receipt: {GetType().Name} paid ${Amount:N2}");
    }
}
