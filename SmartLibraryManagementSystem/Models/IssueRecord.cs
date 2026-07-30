namespace SmartLibraryManagementSystem.Models
{
    public class IssueRecord
    {
        public int IssueID { get; set; }
        public int MemberID { get; set; }
        public int BookID { get; set; }
        public string IssueDate { get; set; }
        public string ReturnDate { get; set; }
    }
}