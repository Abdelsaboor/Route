namespace Advanced_session_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Generic Class
            // Generic class: a class that uses a type parameter <T> decided when creating an object.
            // Why use generics: type safety at compile time, code reuse without duplication, and no boxing/unboxing.
            #endregion

            #region Q2 - Container<T>
            Console.WriteLine("--- Q2: Container<T> ---");
            Container<string> container = new Container<string>();

            Console.Write("Enter first item: ");
            string item1 = Console.ReadLine() ?? "";
            container.Add(item1);

            Console.Write("Enter second item: ");
            string item2 = Console.ReadLine() ?? "";
            container.Add(item2);

            Console.WriteLine("Item 0: " + container.Get(0));
            Console.WriteLine("Item 1: " + container.Get(1));
            Console.WriteLine();
            #endregion

            #region Q3 - Multiple Type Parameters & Pair<TKey, TValue>
            // Multiple type parameters let a class or method work with more than one generic type.
            Console.WriteLine("--- Q3: Pair<TKey, TValue> ---");
            Console.Write("Enter Pair Key (int): ");
            int key = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter Pair Value (string): ");
            string value = Console.ReadLine() ?? "";

            Pair<int, string> pair = new Pair<int, string>(key, value);
            Console.WriteLine($"Key = {pair.Key}, Value = {pair.Value}");
            Console.WriteLine();
            #endregion

            #region Q4 - Generic Method & Swap<T>
            // A generic method defines its own <T> parameter so it works with any data type.
            Console.WriteLine("--- Q4: Swap<T> ---");
            Console.Write("Enter first number: ");
            int a = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter second number: ");
            int b = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine($"Before Swap: {a}, {b}");
            GenericMethods.Swap(ref a, ref b);
            Console.WriteLine($"After Swap : {a}, {b}");
            Console.WriteLine();
            #endregion

            #region Q5 - FindMax<T>
            Console.WriteLine("--- Q5: FindMax<T> ---");
            Console.Write("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine() ?? "0");

            int max = GenericMethods.FindMax(num1, num2);
            Console.WriteLine("Max: " + max);
            Console.WriteLine();
            #endregion

            #region Q6 - Generic Interface & IRepository<T>
            // A generic interface defines a reusable contract using a type parameter <T>.
            Console.WriteLine("--- Q6: IRepository<T> ---");
            IRepository<string> repo = new Repository<string>();

            Console.Write("Enter item to save in repository: ");
            string repoItem = Console.ReadLine() ?? "";
            repo.Add(repoItem);

            Console.WriteLine("Saved in Repo: " + repo.Get(0));
            Console.WriteLine();
            #endregion

            #region Q7 - struct Constraint
            // where T : struct restricts T to non-nullable value types (int, double, struct).
            Console.WriteLine("--- Q7: struct Constraint ---");
            Console.Write("Enter value-type number: ");
            int boxNumber = int.Parse(Console.ReadLine() ?? "0");

            ValueHolder<int> valueHolder = new ValueHolder<int>();
            valueHolder.Value = boxNumber;
            Console.WriteLine("ValueHolder<int>: " + valueHolder.Value);
            Console.WriteLine();
            #endregion

            #region Q8 - class Constraint
            // where T : class restricts T to reference types.
            Console.WriteLine("--- Q8: class Constraint ---");
            Console.Write("Enter reference-type text: ");
            string refText = Console.ReadLine() ?? "";

            RefHolder<string> refHolder = new RefHolder<string>();
            refHolder.Value = refText;
            Console.WriteLine("RefHolder<string>: " + refHolder.Value);
            Console.WriteLine();
            #endregion

            #region Q9 - new() Constraint
            // where T : new() requires T to have a public parameterless constructor.
            Console.WriteLine("--- Q9: new() Constraint ---");
            Creator<SampleItem> creator = new Creator<SampleItem>();
            SampleItem created = creator.Create();

            Console.Write("Enter name for new() created item: ");
            created.Name = Console.ReadLine() ?? "";
            Console.WriteLine("Created: " + created.Name);
            Console.WriteLine();
            #endregion

            #region Q10 - Interface Constraint
            // where T : IInterface requires T to implement that interface.
            Console.WriteLine("--- Q10: Interface Constraint ---");
            Printer<SampleItem> printer = new Printer<SampleItem>();
            printer.Show(created);
            Console.WriteLine();
            #endregion

            #region Q11 - Base Class Constraint
            // where T : BaseClass requires T to be BaseClass or inherit from it.
            Console.WriteLine("--- Q11: Base Class Constraint ---");
            ItemManager<SampleItem> manager = new ItemManager<SampleItem>();
            manager.PrintName(created);
            Console.WriteLine();
            #endregion

            #region Q12 - Multiple Constraints
            // Multiple constraints are separated by commas after 'where T : ...' (new() goes last).
            Console.WriteLine("--- Q12: Multiple Constraints ---");
            MultiConstraint<SampleItem> multi = new MultiConstraint<SampleItem>();

            Console.Write("Enter item name: ");
            string itemName = Console.ReadLine() ?? "";
            multi.CreateWithName(itemName);
            Console.WriteLine();
            #endregion

            #region Q13 - default Keyword
            // default(T) returns null for reference types and 0 / false / zeroed struct for value types.
            #endregion

            #region Q14 - SafeList<T>
            Console.WriteLine("--- Q14: SafeList<T> ---");
            SafeList<int> safeList = new SafeList<int>();

            Console.Write("Enter a number to add to SafeList: ");
            int safeNumber = int.Parse(Console.ReadLine() ?? "0");
            safeList.Add(safeNumber);

            Console.Write("Enter index to read (e.g. 0 or 5): ");
            int index = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine($"Result at index {index}: {safeList.Get(index)}");
            Console.WriteLine();
            #endregion

            #region Q15 - Covariance & out Keyword
            // Covariance lets you use a more derived type than originally specified.
            // The 'out' keyword restricts T to output/return positions for type safety.
            Console.WriteLine("--- Q15: Covariance (out) ---");
            Console.Write("Enter Dog name: ");
            string dogName = Console.ReadLine() ?? "";

            IProducer<Dog> dogProducer = new DogProducer(dogName);
            IProducer<Animal> animalProducer = dogProducer;

            Animal animal = animalProducer.Produce();
            Console.WriteLine("Produced Animal: " + animal.Name);
            #endregion
        }
    }
}
