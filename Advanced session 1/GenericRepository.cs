namespace Advanced_session_1
{
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int index);
    }

    public class Repository<T> : IRepository<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            return items[index];
        }
    }
}
