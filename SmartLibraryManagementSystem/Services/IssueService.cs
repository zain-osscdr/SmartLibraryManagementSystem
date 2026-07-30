using System.Data.SQLite;
using SmartLibraryManagementSystem.Database;

namespace SmartLibraryManagementSystem.Services
{
    public class IssueService
    {
        public void IssueBook()
        {
            try
            {
                Console.Write("Issue ID: ");
                int issueId = int.Parse(Console.ReadLine()!);

                Console.Write("Member ID: ");
                int memberId = int.Parse(Console.ReadLine()!);

                Console.Write("Book ID: ");
                int bookId = int.Parse(Console.ReadLine()!);

                Console.Write("Issue Date: ");
                string issueDate = Console.ReadLine()!;

                Console.Write("Return Date: ");
                string returnDate = Console.ReadLine()!;

                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query =
                        @"INSERT INTO IssuedBooks
                        VALUES (@issueId,@memberId,@bookId,@issueDate,@returnDate)";

                    SQLiteCommand cmd =
                        new SQLiteCommand(query, connection);

                    cmd.Parameters.AddWithValue("@issueId", issueId);
                    cmd.Parameters.AddWithValue("@memberId", memberId);
                    cmd.Parameters.AddWithValue("@bookId", bookId);
                    cmd.Parameters.AddWithValue("@issueDate", issueDate);
                    cmd.Parameters.AddWithValue("@returnDate", returnDate);

                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Book Issued Successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void ViewIssuedBooks()
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM IssuedBooks";

                SQLiteCommand cmd =
                    new SQLiteCommand(query, connection);

                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine(
                        $"{reader["IssueID"]} | " +
                        $"{reader["MemberID"]} | " +
                        $"{reader["BookID"]} | " +
                        $"{reader["IssueDate"]} | " +
                        $"{reader["ReturnDate"]}");
                }
            }
        }

        public void ReturnBook()
        {
            try
            {
                Console.Write("Enter Issue ID: ");
                int issueId = int.Parse(Console.ReadLine()!);

                using (var connection = DatabaseManager.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM IssuedBooks WHERE IssueID=@issueId";

                    SQLiteCommand cmd =
                        new SQLiteCommand(query, connection);

                    cmd.Parameters.AddWithValue("@issueId", issueId);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        Console.WriteLine("Book Returned Successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Issue Record Not Found.");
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