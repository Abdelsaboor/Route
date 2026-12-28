using TaskOopSession4.Payments;

namespace TaskOopSession4;

internal class Program
{
    static void Main(string[] args)
    {
        decimal creditCardAmount = ReadAmount("Enter Credit Card Payment Amount: ");
        decimal cashAmount = ReadAmount("Enter Cash Payment Amount: ");

        Console.WriteLine();

        PaymentMethod[] payments =
        [
            new CreditCardPayment(creditCardAmount),
            new CashPayment(cashAmount)
        ];

        for (int i = 0; i < payments.Length; i++)
        {
            PaymentMethod payment = payments[i];

            payment.Pay();
            payment.PrintReceipt();

            if (payment is IRefundable refundable)
            {
                refundable.Refund();
            }

            if (i < payments.Length - 1)
            {
                Console.WriteLine("--------------------------------------------------");
            }
        }
    }

    static decimal ReadAmount(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                return amount;
            }

            Console.WriteLine("Please enter a valid amount greater than 0.");
        }
    }
}
