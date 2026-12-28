namespace Advanced_session_1
{
    public interface IProducer<out T>
    {
        T Produce();
    }

    public class Animal
    {
        public string Name { get; set; } = "";
    }

    public class Dog : Animal
    {
    }

    public class DogProducer : IProducer<Dog>
    {
        private string dogName;

        public DogProducer(string name)
        {
            dogName = name;
        }

        public Dog Produce()
        {
            Dog dog = new Dog();
            dog.Name = dogName;
            return dog;
        }
    }
}
