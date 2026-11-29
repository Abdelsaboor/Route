using static OOP_session_1.Program;

namespace OOP_session_1
{
    internal class Program
    {
        #region Q1
        //public struct DeliveryAddress
        //{
        //    public string Street { get; set; }
        //    public string City { get; set; }
        //}
        //public class Customer
        //{
        //    public string Name { get; set; }
        //}
        #endregion


        #region Q2 - Encapsulation
        //1 . All data is public, meaning any code can access and modify it directly.
        //2. There is no validation to prevent the entry of invalid values
        //3. It is possible to store `null` or an empty string in the `Description` field.
        //4. There is no control over the data modification process, and no protection for previously valid values.
        //public struct Shipment
        //{
        //    private string _description;
        //    private double _weight;
        //    private decimal _deliveryFee;

        //    public string Description
        //    {
        //        get
        //        {
        //            return _description;
        //        }
        //        set
        //        {
        //            if (!string.IsNullOrWhiteSpace(value))
        //            {
        //                _description = value;
        //            }
        //        }
        //    }

        //    public double Weight
        //    {
        //        get
        //        {
        //            return _weight;
        //        }
        //        set
        //        {
        //            if (value > 0)
        //            {
        //                _weight = value;
        //            }
        //        }
        //    }

        //    public decimal DeliveryFee
        //    {
        //        get
        //        {
        //            return _deliveryFee;
        //        }
        //        set
        //        {
        //            if (value > 0)
        //            {
        //                _deliveryFee = value;
        //            }
        //        }
        //    }
        //}

        #endregion

        static void Main(string[] args)
        {
            #region Q1 - Value Type vs Reference Type



            //DeliveryAddress address1 = new DeliveryAddress
            //{
            //    City = "Cairo",
            //    Street = "Tahrir Street"
            //};

            //DeliveryAddress address2 = address1;

            //address2.City = "Giza";

            //Console.WriteLine("Original Address: " + address1.City);
            //Console.WriteLine("Copied Address: " + address2.City);
            //// Output:not changed, Original Address: Cairo, Copied Address: Giza because structs are value types, and when we assign address1 to address2, a copy of the value is made. Therefore, changing address2 does not affect address1.

            //Customer customer1 = new Customer
            //{
            //    Name = "Ahmed"
            //};
            //Customer customer2 = customer1;

            //customer2.Name = "Mohamed";

            //Console.WriteLine("Customer 1: " + customer1.Name);
            //Console.WriteLine("Customer 2: " + customer2.Name);
            //// Output: changed, Customer 1: Mohamed, Customer 2: Mohamed because classes are reference types, and when we assign customer1 to customer2, both variables refer to the same object in memory. Therefore, changing customer2 also changes customer1.
            #endregion

            #region Q1 part 2 - DeliveryAddress
            // DeliveryAddress originalAddress =
            //new DeliveryAddress("Cairo", "Tahrir Street", 15);

            // DeliveryAddress copiedAddress = originalAddress;

            // copiedAddress.Street = "Makram Ebeid Street";

            // Console.WriteLine("Original Address: " +
            //                   originalAddress.GetFullAddress());

            // Console.WriteLine("Copied Address: " +
            //                   copiedAddress.GetFullAddress());
            #endregion


            #region Q6
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Information");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Weight: ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                Console.Write("Building Number: ");
                int buildingNumber = Convert.ToInt32(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(
                    city,
                    street,
                    buildingNumber
                );

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                bool added = center.AddShipment(shipment);

                if (added)
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to add shipment.");
                }
            }

            Console.WriteLine("\n===== All Shipments =====");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nShipment {i + 1}:");
                center[i].PrintShipment();
            }

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment searchedShipment = center[searchCode];

            if (!string.IsNullOrWhiteSpace(searchedShipment.TrackingCode))
            {
                Console.WriteLine("\n===== Shipment Found =====");
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n===== Struct Copy Demonstration =====");

            DeliveryAddress originalAddress = new DeliveryAddress(
                "Cairo",
                "Nasr Street",
                15
            );

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.City = "Alexandria";

            Console.WriteLine("Original Address:");
            Console.WriteLine(originalAddress.GetFullAddress());

            Console.WriteLine("Copied Address:");
            Console.WriteLine(copiedAddress.GetFullAddress());
        }
            #endregion

    }}
