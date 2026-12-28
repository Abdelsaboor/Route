namespace Advanced_session_2
{
    public static class StoreHelper
    {
        // Used Func<Product, bool> because it takes a Product and returns true/false to filter products.
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }

        // Used Action<Product> because it takes a Product and returns void (prints without returning a value).
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }

        // Used Func<Product, string> because it takes a Product and returns a transformed string result.
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transformer)
        {
            List<string> result = new List<string>();

            foreach (Product product in products)
            {
                result.Add(transformer(product));
            }

            return result;
        }

        // Used Predicate<Product> because it represents a boolean test on a Product for filtering.
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }
    }
}
