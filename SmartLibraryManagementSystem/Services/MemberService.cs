using System.Data.SQLite;
using SmartLibraryManagementSystem.Database;

namespace SmartLibraryManagementSystem.Services
{
    public class MemberService
    {
        public void AddMember()
        {
            try
            {
                Console.Write("Member ID: ");
                int id = int.Parse(Console.ReadLine()!);

                Console.Write("Name: ");
                string name = Console.ReadLine()!;

                Console.Write("Contact Number: ");
                string contact = Console.ReadLine()!;

                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO Members VALUES (@id,@name,@contact)";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@contact", contact);

                        cmd.ExecuteNonQuery();

                        Console.WriteLine("Member Added Successfully.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void ViewMembers()
        {
            try
            {
                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT * FROM Members";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader =
                            cmd.ExecuteReader())
                        {
                            bool found = false;

                            while (reader.Read())
                            {
                                found = true;

                                Console.WriteLine(
                                    $"{reader["MemberID"]} | " +
                                    $"{reader["Name"]} | " +
                                    $"{reader["ContactNumber"]}");
                            }

                            if (!found)
                            {
                                Console.WriteLine("No Members Found.");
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
    }
}