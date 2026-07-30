namespace SmartLibraryManagementSystem.Models
{
    public class Member : Person
    {
        public string ContactNumber { get; set; }

        public Member()
        {
        }

        public Member(int id, string name, string contact)
            : base(id, name)
        {
            ContactNumber = contact;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Contact: {ContactNumber}");
        }
    }
}