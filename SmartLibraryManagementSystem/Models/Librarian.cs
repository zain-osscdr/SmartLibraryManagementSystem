namespace SmartLibraryManagementSystem.Models
{
    public class Librarian : Person
    {
        public string Shift { get; set; }

        public Librarian()
        {
        }

        public Librarian(int id, string name, string shift)
            : base(id, name)
        {
            Shift = shift;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Shift: {Shift}");
        }
    }
}