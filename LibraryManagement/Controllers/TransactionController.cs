using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;
using LibraryManagement.Services;


namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly TransactionService _transactionService;

        public TransactionController(TransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost("IssueBook/{bookId}/{memberId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult IssueBook(int bookId, int memberId)
        {
            var res = _transactionService.IssueBook(bookId, memberId);
            // NotFound - 404
            if (bookId<=0||memberId<=100)
            {
                return NotFound($"Invalid book ID {bookId} or member ID {memberId}. Please check the provided IDs.");
            }
            // BadRequest - 400
            if (res == null)
            {
                return BadRequest($"Invalid book ID {bookId} or member ID {memberId}. Please check the provided IDs.");
            }
            // Ok - 200
            return Ok(res);
            
        }

        [HttpPost("ReturnBook/{bookId}/{memberId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ReturnBook(int bookId, int memberId)
        {
            //BadRequest - 400
            if (bookId <= 0 || memberId <= 100)
            {
                return BadRequest($"Invalid book ID {bookId} or member ID {memberId}. Please check the provided IDs.");
            }
            if(bookId == null || memberId == null)
            {
                return NotFound("Book ID or Member ID cannot be null.");
            }

                var res = _transactionService.ReturnBook(bookId, memberId);
            // Ok - 200
            return Ok(res);
        }

    }
}
