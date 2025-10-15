namespace DelegatesAndEvents.Models
{
    public class Person
    {
        public string Name { get; }
        public float Age { get; }

        public Person(string name, float age)
        {
            Name = name;
            Age = age;
        }
    }
}
