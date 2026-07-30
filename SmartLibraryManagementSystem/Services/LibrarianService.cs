using System.Data.SQLite;
using SmartLibraryManagementSystem.Database;

namespace SmartLibraryManagementSystem.Services
{
    public class LibrarianService
    {
        public void AddLibrarian()
        {
            try
            {
                Console.Write("Librarian ID: ");
                int id = int.Parse(Console.ReadLine()!);

                Console.Write("Name: ");
                string name = Console.ReadLine()!;

                Console.Write("Shift: ");
                string shift = Console.ReadLine()!;

                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO Librarians VALUES (@id,@name,@shift)";

                    SQLiteCommand cmd =
                        new SQLiteCommand(query, connection);

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@shift", shift);

                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Librarian Added Successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void ViewLibrarians()
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Librarians";

                SQLiteCommand cmd =
                    new SQLiteCommand(query, connection);

                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine(
                        $"{reader["LibrarianID"]} | " +
                        $"{reader["Name"]} | " +
                        $"{reader["Shift"]}");
                }
            }
        }
    }
}