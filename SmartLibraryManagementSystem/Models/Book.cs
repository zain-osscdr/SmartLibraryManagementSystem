namespace SmartLibraryManagementSystem.Models
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }

        public Book()
        {
        }

        public Book(int id, string title, string author, string category)
        {
            BookID = id;
            Title = title;
            Author = author;
            Category = category;
        }

        // Method Overloading
        public void AddBook(string title)
        {
            Title = title;
        }

        public void AddBook(string title, string author)
        {
            Title = title;
            Author = author;
        }
    }
}