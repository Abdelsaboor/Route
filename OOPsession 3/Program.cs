namespace OOPsession_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01

            // Q1:
            // a) Overloading = same method name with different parameters in the same class (compile-time).
            //    Overriding = redefining a virtual method from the base class in a child class with the same signature (runtime).
            // b) Static Binding = resolved at compile time based on reference type.
            //    Dynamic Binding = resolved at runtime based on the actual object type.

            // Q2:
            // a) sealed on a class prevents any class from inheriting from it.
            // b) A sealed class cannot be inherited at all; a sealed method cannot be overridden again in subclasses.
            // c) No, a sealed method cannot be overridden because the sealed keyword stops the override chain.

            #endregion

            #region Part 02

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine() ?? "";
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\nEnter Driver Data");
            Console.Write("Driver ID: ");
            int driverId = int.Parse(Console.ReadLine() ?? "1");

            Console.Write("Driver Full Name: ");
            string driverName = Console.ReadLine() ?? "";

            Console.Write("Driver Phone Number: ");
            string driverPhone = Console.ReadLine() ?? "";

            Driver driver = new Driver(driverId, driverName, driverPhone);
            center.Driver = driver;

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

            DeliveryAddress standardAddress = new DeliveryAddress(standardCity, standardStreet, standardBuilding);
            StandardShipment standardShipment = new StandardShipment(
                standardCode, standardDescription, standardWeight, standardFee, standardAddress);

            if (center.AddShipment(standardShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }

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

            DeliveryAddress expressAddress = new DeliveryAddress(expressCity, expressStreet, expressBuilding);
            ExpressShipment expressShipment = new ExpressShipment(
                expressCode, expressDescription, expressWeight, expressFee, expressAddress, extraFee);

            if (center.AddShipment(expressShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }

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
                internationalCity, internationalStreet, internationalBuilding);
            InternationalShipment internationalShipment = new InternationalShipment(
                internationalCode, internationalDescription, internationalWeight, internationalFee,
                internationalAddress, country, customsFee);

            if (center.AddShipment(internationalShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }

            Console.WriteLine();
            center.PrintAllShipments();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine("==========================================\n");

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(internationalShipment);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");

            Console.Write("Enter New Weight: ");
            decimal newWeight = decimal.Parse(Console.ReadLine() ?? "0");
            standardShipment.UpdateWeight(newWeight);
            Console.WriteLine($"Updated Weight : {standardShipment.Weight} KG");

            Console.Write("Enter Extra Packing Weight: ");
            decimal packingWeight = decimal.Parse(Console.ReadLine() ?? "0");
            standardShipment.UpdateWeight(newWeight, packingWeight);
            Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight} KG");

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine("==========================================");

            Shipment[] shipments = { standardShipment, expressShipment, internationalShipment };
            foreach (Shipment s in shipments)
            {
                Console.WriteLine();
                s.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Sealed Class & Sealed Method");
            Console.WriteLine("==========================================");

            Console.Write("Enter Completed Shipment Tracking Code: ");
            string completedCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string completedDesc = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal completedWeight = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            decimal completedFee = decimal.Parse(Console.ReadLine() ?? "0");

            CompletedShipment completed = new CompletedShipment(
                completedCode, completedDesc, completedWeight, completedFee, standardAddress);
            completed.PrintShipment();
            // Cannot inherit from CompletedShipment because it is sealed.

            Console.WriteLine();
            Console.Write("Enter Priority International Tracking Code: ");
            string priorityCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string priorityDesc = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal priorityWeight = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            decimal priorityFee = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Destination Country: ");
            string priorityCountry = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal priorityCustoms = decimal.Parse(Console.ReadLine() ?? "0");

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                priorityCode, priorityDesc, priorityWeight, priorityFee,
                internationalAddress, priorityCountry, priorityCustoms);
            priority.GenerateCustomsReport();
            // Cannot override GenerateCustomsReport() in a child of PriorityInternationalShipment because it is sealed.

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment? searchedShipment = center[searchCode];

            if (searchedShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n===== Remaining Shipments =====");
            center.PrintAllShipments();

            #endregion
        }
    }
}
