using SmartLibraryManagementSystem.Database;
using SmartLibraryManagementSystem.Services;

DatabaseManager.InitializeDatabase();

BookService bookService = new BookService();
MemberService memberService = new MemberService();
LibrarianService librarianService = new LibrarianService();
IssueService issueService = new IssueService();

Console.Title = "Smart Library Management System";
Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    DrawMainMenu();

    Console.ForegroundColor = ConsoleColor.White;
    Console.Write(" Enter your choice ► ");
    Console.ResetColor();

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Error("Please enter a valid number.");
        Pause();
        continue;
    }

    Console.Clear();

    switch (choice)
    {
        case 1:
            Header("ADD BOOK");
            bookService.AddBook();
            break;

        case 2:
            Header("VIEW BOOKS");
            bookService.ViewBooks();
            break;

        case 3:
            Header("SEARCH BOOK");
            bookService.SearchBook();
            break;

        case 4:
            Header("SEARCH BOOK BY AUTHOR");
            bookService.SearchByAuthor();
            break;

        case 5:
            Header("DELETE BOOK");
            bookService.DeleteBook();
            break;

        case 6:
            Header("ADD MEMBER");
            memberService.AddMember();
            break;

        case 7:
            Header("VIEW MEMBERS");
            memberService.ViewMembers();
            break;

        case 8:
            Header("ADD LIBRARIAN");
            librarianService.AddLibrarian();
            break;

        case 9:
            Header("VIEW LIBRARIANS");
            librarianService.ViewLibrarians();
            break;

        case 10:
            Header("ISSUE BOOK");
            issueService.IssueBook();
            break;

        case 11:
            Header("ISSUED BOOKS");
            issueService.ViewIssuedBooks();
            break;

        case 12:
            Header("RETURN BOOK");
            issueService.ReturnBook();
            break;

        case 13:
            ExitScreen();
            return;

        default:
            Error("Invalid menu option.");
            break;
    }

    Pause();
}

void DrawMainMenu()
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════╗");
    Console.WriteLine("║                                                                                    ║");
    Console.WriteLine("║                    SMART LIBRARY MANAGEMENT SYSTEM                                ║");
    Console.WriteLine("║                                                                                    ║");
    Console.WriteLine("║                  Library Automation & Inventory System                            ║");
    Console.WriteLine("║                                                                                    ║");
    Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════╝");
    Console.ResetColor();

    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine($" Date : {DateTime.Now:dddd, dd MMMM yyyy}");
    Console.WriteLine($" Time : {DateTime.Now:hh:mm:ss tt}");
    Console.WriteLine(new string('═', 84));
    Console.ResetColor();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n BOOK MANAGEMENT");
    Console.ResetColor();
    Console.WriteLine(" ───────────────────────────────────────────────────────────────────────────────");
    Console.WriteLine("  1. Add New Book               2. View Books");
    Console.WriteLine("  3. Search Book                4. Search By Author");
    Console.WriteLine("  5. Delete Book");

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n MEMBER MANAGEMENT");
    Console.ResetColor();
    Console.WriteLine(" ───────────────────────────────────────────────────────────────────────────────");
    Console.WriteLine("  6. Add Member                 7. View Members");

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("\n LIBRARIAN MANAGEMENT");
    Console.ResetColor();
    Console.WriteLine(" ───────────────────────────────────────────────────────────────────────────────");
    Console.WriteLine("  8. Add Librarian              9. View Librarians");

    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("\n ISSUE & RETURN MANAGEMENT");
    Console.ResetColor();
    Console.WriteLine(" ───────────────────────────────────────────────────────────────────────────────");
    Console.WriteLine(" 10. Issue Book                11. View Issued Books");
    Console.WriteLine(" 12. Return Book");

    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\n SYSTEM");
    Console.ResetColor();
    Console.WriteLine(" ───────────────────────────────────────────────────────────────────────────────");
    Console.WriteLine(" 13. Exit Application");

    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("\n════════════════════════════════════════════════════════════════════════════════════");
    Console.ResetColor();
}

void Header(string title)
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════╗");
    Console.WriteLine($"║{title.PadLeft((82 + title.Length) / 2).PadRight(82)}║");
    Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════╝");
    Console.ResetColor();

    Console.WriteLine();
}

void Success(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("✔ " + message);
    Console.ResetColor();
}

void Error(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ " + message);
    Console.ResetColor();
}

void Pause()
{
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("\n────────────────────────────────────────────────────────────────────────────────────");
    Console.WriteLine(" Press any key to return to the Main Menu...");
    Console.ResetColor();
    Console.ReadKey(true);
}

void ExitScreen()
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine();
    Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════╗");
    Console.WriteLine("║                                                                                    ║");
    Console.WriteLine("║              Thank You for Using Smart Library Management System                  ║");
    Console.WriteLine("║                                                                                    ║");
    Console.WriteLine("║                       Have a Great Day!                                           ║");
    Console.WriteLine("║                                                                                    ║");
    Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════╝");
    Console.ResetColor();

    Thread.Sleep(1500);
}