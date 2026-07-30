namespace SmartLibraryManagementSystem.Models
{
    public class Person
    {
        protected int id;
        protected string name;

        public Person()
        {
        }

        public Person(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Name: {name}");
        }
    }
}