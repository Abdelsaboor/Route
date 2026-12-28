namespace Advanced_session_1
{
    public class ValueHolder<T> where T : struct
    {
        public T Value { get; set; }
    }

    public class RefHolder<T> where T : class
    {
        public T? Value { get; set; }
    }

    public class Creator<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }

    public interface IPrintable
    {
        void Print();
    }

    public class BaseItem
    {
        public string Name { get; set; } = "";
    }

    public class SampleItem : BaseItem, IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Item: " + Name);
        }
    }

    public class Printer<T> where T : IPrintable
    {
        public void Show(T item)
        {
            item.Print();
        }
    }

    public class ItemManager<T> where T : BaseItem
    {
        public void PrintName(T item)
        {
            Console.WriteLine("Name: " + item.Name);
        }
    }

    public class MultiConstraint<T> where T : BaseItem, IPrintable, new()
    {
        public T CreateWithName(string name)
        {
            T item = new T();
            item.Name = name;
            item.Print();
            return item;
        }
    }
}
