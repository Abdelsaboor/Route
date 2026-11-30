namespace OOP_session_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 01

            #region Q1 ( a)
            //The difference is that a class is a Reference Type, and struct is a Value Type 
            #endregion

            #region Q1 (b)
            //1. class support inheritance andd polymorphism
            //2. it support complex object 
            //3. it support default constructor and destructor
            //4. it support access modifiers
            #endregion

            #region Q2
            //a. the parent class is shipment
            //b. the child class is ExpressShipment
            //c. the inherited member is TrackingCode
            //d. because it allows multiple classes to reuse properties and methods from a common base class instead of writing the same code repeatedly.

            #endregion

            #endregion

            #region part 02

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine() ?? "";

            DeliveryCenter center = new DeliveryCenter(centerName);

            // Standard Shipment

            Console.WriteLine("\nEnter Standard Shipment Data");

            Console.Write("Tracking Code: ");
            string standardCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string standardCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int standardBuilding = int.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress standardAddress = new DeliveryAddress(
                standardCity,
                standardStreet,
                standardBuilding
            );

            StandardShipment standardShipment = new StandardShipment(
                standardCode,
                standardDescription,
                standardWeight,
                standardFee,
                standardAddress
            );

            if (center.AddShipment(standardShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }

            // Express Shipment

            Console.WriteLine("\nEnter Express Shipment Data");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string expressCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress expressAddress = new DeliveryAddress(
                expressCity,
                expressStreet,
                expressBuilding
            );

            ExpressShipment expressShipment = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressFee,
                expressAddress,
                extraFee
            );

            if (center.AddShipment(expressShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }

            // International Shipment

            Console.WriteLine("\nEnter International Shipment Data");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string internationalCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress internationalAddress = new DeliveryAddress(
                internationalCity,
                internationalStreet,
                internationalBuilding
            );

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    internationalCode,
                    internationalDescription,
                    internationalWeight,
                    internationalFee,
                    internationalAddress,
                    country,
                    customsFee
                );

            if (center.AddShipment(internationalShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }

            // Print All Shipments

            Console.WriteLine("\n===== All Shipments =====");

            center.PrintAllShipments();

            // Search Shipment

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment searchedShipment = center[searchCode];

            if (searchedShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // Print Remaining Shipments

            Console.WriteLine("\n===== Remaining Shipments =====");

            center.PrintAllShipments();

            #endregion
        }
    }
}
