using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class TransactionService
    {
        private readonly BookService _bookService;
        private readonly MemberService _memberService;

        public TransactionService(BookService bookService, MemberService memberService)
        {
            _bookService = bookService;
            _memberService = memberService;
        }

        public bool IssueBook(int bookId, int memberId)
        {
            var book = _bookService.GetBookById(bookId);
            var member = _memberService.GetMemberById(memberId);
            if (book == null || member == null || book.IsIssued)
            {
                return false; // Book not found, member not found, or book already issued
            }
            book.IsIssued = true;
            book.IssuedToMemberId = memberId;
            _bookService.SaveBooks(); // Save the updated book state
            return true; // Book issued successfully
            
        }

        public bool ReturnBook(int bookId, int memberId)
        {
            var book = _bookService.GetBookById(bookId);
            if (book == null || !book.IsIssued || book.IssuedToMemberId != memberId)
            {
                return false; // Book not found, not issued, or issued to a different member
            }
            book.IsIssued = true;
            book.IssuedToMemberId = null; // Reset the issued member ID
            _bookService.SaveBooks();
            return true;

        }

        
    }
}
