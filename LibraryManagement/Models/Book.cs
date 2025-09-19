namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public bool IsIssued { get; set; } 
         
        public int? IssuedToMemberId { get; set; }
    }
}
