using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;
using LibraryManagement.Services;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("GetAllBooks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public ActionResult<List<Book>> GetAll()
        {

            // Ok - 200
            return _bookService.GetAllBooks();
        } 

        [HttpGet("GetBooksDataById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public ActionResult<Book> GetBook(int id)
        {
            var book = _bookService.GetBookById(id);

            // BadRequest - 400 
            if (id <= 0)
            {
                return BadRequest($"Invalid book ID {id} Provided.");
            }

            // NotFound - 404
            if (book == null)
            {
                return NotFound("Book Not Found");
            }
            // Ok - 200
            return Ok(book);
        }

        [HttpDelete("DeleteBookById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<Book> DeleteBook(int id)
        {
            var res = _bookService.DeleteBook(id);
            // NotFound - 404
            if (!res)
            {
                return NotFound($"Book with ID {id} not found.");
            }
            // Ok - 200
            return Ok(res);
        }
    }
}
