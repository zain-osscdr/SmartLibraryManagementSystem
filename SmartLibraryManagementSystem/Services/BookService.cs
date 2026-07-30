using System.Data.SQLite;
using SmartLibraryManagementSystem.Database;

namespace SmartLibraryManagementSystem.Services
{
    public class BookService
    {
        public void AddBook()
        {
            try
            {
                Console.Write("Book ID: ");
                int id = int.Parse(Console.ReadLine()!);

                Console.Write("Title: ");
                string title = Console.ReadLine()!;

                Console.Write("Author: ");
                string author = Console.ReadLine()!;

                Console.Write("Category: ");
                string category = Console.ReadLine()!;

                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO Books VALUES (@id,@title,@author,@category)";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@author", author);
                        cmd.Parameters.AddWithValue("@category", category);

                        cmd.ExecuteNonQuery();
                    }

                    Console.WriteLine("Book Added Successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void ViewBooks()
        {
            try
            {
                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT * FROM Books";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader =
                            cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine(
                                    $"{reader["BookID"]} | " +
                                    $"{reader["Title"]} | " +
                                    $"{reader["Author"]} | " +
                                    $"{reader["Category"]}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void SearchBook()
        {
            try
            {
                Console.Write("Enter Book ID: ");
                int id = int.Parse(Console.ReadLine()!);

                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT * FROM Books WHERE BookID=@id";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SQLiteDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Console.WriteLine(
                                    $"{reader["BookID"]} | " +
                                    $"{reader["Title"]} | " +
                                    $"{reader["Author"]} | " +
                                    $"{reader["Category"]}");
                            }
                            else
                            {
                                Console.WriteLine("Book Not Found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void SearchByAuthor()
        {
            try
            {
                Console.Write("Enter Author Name: ");
                string author = Console.ReadLine()!;

                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT * FROM Books WHERE Author=@author";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@author", author);

                        using (SQLiteDataReader reader =
                            cmd.ExecuteReader())
                        {
                            bool found = false;

                            while (reader.Read())
                            {
                                found = true;

                                Console.WriteLine(
                                    $"{reader["BookID"]} | " +
                                    $"{reader["Title"]} | " +
                                    $"{reader["Author"]} | " +
                                    $"{reader["Category"]}");
                            }

                            if (!found)
                            {
                                Console.WriteLine("No Books Found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void DeleteBook()
        {
            try
            {
                Console.Write("Enter Book ID to Delete: ");
                int id = int.Parse(Console.ReadLine()!);

                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM Books WHERE BookID=@id";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            Console.WriteLine("Book Deleted Successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Book Not Found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}