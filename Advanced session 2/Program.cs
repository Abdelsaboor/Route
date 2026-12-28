namespace Advanced_session_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };

            Console.Write("Do you want to add a product to the catalog? (y/n): ");
            string addChoice = Console.ReadLine() ?? "n";
            if (addChoice.Trim().ToLower() == "y")
            {
                Console.Write("Product Id: ");
                int id = int.Parse(Console.ReadLine() ?? "11");

                Console.Write("Product Name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Category: ");
                string category = Console.ReadLine() ?? "";

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine() ?? "0");

                Console.Write("Stock: ");
                int stock = int.Parse(Console.ReadLine() ?? "0");

                catalog.Add(new Product
                {
                    Id = id,
                    Name = name,
                    Category = category,
                    Price = price,
                    Stock = stock
                });
            }

            Console.Write("Enter category to search (e.g. Electronics): ");
            string searchCategory = Console.ReadLine() ?? "Electronics";

            Console.Write("Enter max price for search (e.g. 50): ");
            double maxPrice = double.Parse(Console.ReadLine() ?? "50");

            Console.Write("Enter Clothing max price (e.g. 100): ");
            double clothingMaxPrice = double.Parse(Console.ReadLine() ?? "100");

            Console.Write("Enter expensive price threshold (e.g. 100): ");
            double expensiveThreshold = double.Parse(Console.ReadLine() ?? "100");

            Console.Write("Enter low-stock limit (e.g. 20): ");
            int lowStockLimit = int.Parse(Console.ReadLine() ?? "20");

            Console.WriteLine();

            #region Task 01 - Smart Product Search (Func<Product, bool>)
            List<Product> byCategory = StoreHelper.SearchProducts(
                catalog, p => p.Category.Equals(searchCategory, StringComparison.OrdinalIgnoreCase));
            PrintSearchResult($"--- {searchCategory} ---", byCategory);

            List<Product> underPrice = StoreHelper.SearchProducts(catalog, p => p.Price < maxPrice);
            PrintSearchResult($"--- Under ${maxPrice} ---", underPrice);

            List<Product> inStock = StoreHelper.SearchProducts(catalog, p => p.Stock > 0);
            PrintSearchResult("--- In Stock ---", inStock);

            List<Product> clothingUnder = StoreHelper.SearchProducts(
                catalog, p => p.Category == "Clothing" && p.Price < clothingMaxPrice);
            PrintSearchResult($"--- Clothing Under ${clothingMaxPrice} ---", clothingUnder);
            #endregion

            #region Task 03.1 - Print Reports (Action<Product>)
            Console.WriteLine("--- Short Report ---");
            StoreHelper.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine();

            Console.WriteLine("--- Detailed Report ---");
            StoreHelper.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            Console.WriteLine();
            #endregion

            #region Task 03.2 - Transform Products (Func<Product, string>)
            Console.WriteLine("--- Summary List ---");
            List<string> summaries = StoreHelper.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (string summary in summaries)
            {
                Console.WriteLine(summary);
            }
            Console.WriteLine();

            Console.WriteLine("--- Price Labels ---");
            List<string> labels = StoreHelper.TransformProducts(
                catalog, p => p.Price > expensiveThreshold ? "Expensive!" : "Affordable");
            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
            }
            Console.WriteLine();
            #endregion

            #region Task 03.3 - Filter Products (Predicate<Product>)
            Console.WriteLine("--- Low-Stock Alert ---");
            List<Product> lowStock = StoreHelper.FilterProducts(catalog, p => p.Stock < lowStockLimit);
            foreach (Product p in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }
            #endregion
        }

        static void PrintSearchResult(string title, List<Product> products)
        {
            Console.WriteLine(title);
            foreach (Product p in products)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
            }
            Console.WriteLine();
        }
    }
}
