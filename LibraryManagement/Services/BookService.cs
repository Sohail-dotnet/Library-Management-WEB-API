using LibraryManagement.Models;
using System.Text.Json;

namespace LibraryManagement.Services
{
    public class BookService
    {
        private readonly string _bookPath;

        private List<Book> _books;

        public BookService(IConfiguration config)
        {
            _bookPath = config["Paths:BookPath"];
            _books = File.Exists(_bookPath) 
                ? JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(_bookPath)) ?? new List<Book>() 
                : new List<Book>();
        }

        public void SaveBooks()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_bookPath, JsonSerializer.Serialize(_books, options));
        }
        public List<Book> GetAllBooks() => _books;

        public Book? GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);
        public bool DeleteBook(int id)
        {
            var book = GetBookById(id);
            if (book == null)
            {
                return false;
            }
            _books.Remove(book);
            SaveBooks();
            return true;
        }
    }
}
