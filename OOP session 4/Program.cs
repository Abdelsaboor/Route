namespace OOP_session_4;

internal class Program
{
    static void Main(string[] args)
    {
        #region Part 01

        // Q1:
        // a) Abstraction is hiding implementation details and showing only the essential features of an object.
        // b) It is a core OOP pillar because it reduces complexity, improves maintainability, and enforces clear contracts.

        // Q2:
        // a) An abstract class can have fields, constructors, and both abstract and concrete methods;
        //    an interface defines a contract without constructors or instance fields.
        // b) Choose an interface to define a shared capability across unrelated classes, achieve loose coupling,
        //    or support multiple type inheritance.
        // c) A class cannot inherit from multiple abstract classes, but it can implement multiple interfaces.

        #endregion

        #region Part 02

        Console.WriteLine("Enter Standard Shipment Data");
        string standardCode = ReadText("Tracking Code: ");
        string standardDescription = ReadText("Description: ");
        decimal standardWeight = ReadDecimal("Weight: ");
        decimal standardFee = ReadDecimal("Delivery Fee: ");
        DeliveryAddress standardAddress = ReadAddress();
        StandardShipment standardShipment = new StandardShipment(
            standardCode, standardDescription, standardWeight, standardFee, standardAddress);

        Console.WriteLine("\nEnter Express Shipment Data");
        string expressCode = ReadText("Tracking Code: ");
        string expressDescription = ReadText("Description: ");
        decimal expressWeight = ReadDecimal("Weight: ");
        decimal expressFee = ReadDecimal("Delivery Fee: ");
        DeliveryAddress expressAddress = ReadAddress();
        decimal extraFee = ReadDecimal("Extra Fee: ", allowZero: true);
        ExpressShipment expressShipment = new ExpressShipment(
            expressCode, expressDescription, expressWeight, expressFee, expressAddress, extraFee);

        Console.WriteLine("\nEnter International Shipment Data");
        string internationalCode = ReadText("Tracking Code: ");
        string internationalDescription = ReadText("Description: ");
        decimal internationalWeight = ReadDecimal("Weight: ");
        decimal internationalFee = ReadDecimal("Delivery Fee: ");
        DeliveryAddress internationalAddress = ReadAddress();
        string country = ReadText("Destination Country: ");
        decimal customsFee = ReadDecimal("Customs Fee: ", allowZero: true);
        InternationalShipment internationalShipment = new InternationalShipment(
            internationalCode, internationalDescription, internationalWeight, internationalFee,
            internationalAddress, country, customsFee);

        DeliveryCenter center = new DeliveryCenter("Delivery Center");
        center.AddShipment(standardShipment);
        center.AddShipment(expressShipment);
        center.AddShipment(internationalShipment);

        Console.WriteLine();
        center.PrintAllShipments();

        Console.WriteLine("\n==========================================\n");
        ITrackable[] trackables = [standardShipment, expressShipment, internationalShipment];
        Console.WriteLine("Tracking Status");
        foreach (ITrackable item in trackables)
        {
            Console.WriteLine();
            DeliveryReport.PrintShipment(item);
        }

        Console.WriteLine("\n==========================================\n");
        IInsurable[] insurables = [standardShipment, expressShipment, internationalShipment];
        Console.WriteLine("Insurance");
        foreach (IInsurable item in insurables)
        {
            Console.WriteLine();
            DeliveryReport.PrintInsurance(item);
        }

        Console.WriteLine("\n==========================================\n");
        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

        #endregion
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadText("City: ");
        string street = ReadText("Street: ");
        int buildingNumber = ReadInt("Building Number: ");
        return new DeliveryAddress(city, street, buildingNumber);
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Please enter a valid non-empty value.");
        }
    }

    static decimal ReadDecimal(string prompt, bool allowZero = false)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && (allowZero ? value >= 0 : value > 0))
                return value;

            Console.WriteLine(allowZero
                ? "Please enter a number greater than or equal to 0."
                : "Please enter a number greater than 0.");
        }
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;

            Console.WriteLine("Please enter a valid whole number greater than 0.");
        }
    }
}
