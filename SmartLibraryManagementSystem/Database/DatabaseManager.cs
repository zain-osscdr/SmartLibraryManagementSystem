using System.Data.SQLite;

namespace SmartLibraryManagementSystem.Database
{
    public class DatabaseManager
    {
        private static string connectionString =
            "Data Source=library.db;Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                string createBooksTable =
                @"CREATE TABLE IF NOT EXISTS Books(
                    BookID INTEGER PRIMARY KEY,
                    Title TEXT,
                    Author TEXT,
                    Category TEXT
                );";

                string createMembersTable =
                @"CREATE TABLE IF NOT EXISTS Members(
                    MemberID INTEGER PRIMARY KEY,
                    Name TEXT,
                    ContactNumber TEXT
                );";

                string createLibrariansTable =
                @"CREATE TABLE IF NOT EXISTS Librarians(
                    LibrarianID INTEGER PRIMARY KEY,
                    Name TEXT,
                    Shift TEXT
                );";

                string createIssuesTable =
                @"CREATE TABLE IF NOT EXISTS IssuedBooks(
                    IssueID INTEGER PRIMARY KEY,
                    MemberID INTEGER,
                    BookID INTEGER,
                    IssueDate TEXT,
                    ReturnDate TEXT
                );";

                using (SQLiteCommand cmd1 =
                    new SQLiteCommand(createBooksTable, connection))
                {
                    cmd1.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd2 =
                    new SQLiteCommand(createMembersTable, connection))
                {
                    cmd2.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd3 =
                    new SQLiteCommand(createLibrariansTable, connection))
                {
                    cmd3.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd4 =
                    new SQLiteCommand(createIssuesTable, connection))
                {
                    cmd4.ExecuteNonQuery();
                }
            }
        }
    }
}