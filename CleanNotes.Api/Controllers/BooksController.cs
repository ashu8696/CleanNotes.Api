using CleanNotes.Api.Data;
using CleanNotes.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CleanNotes.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        public readonly BookStoreContext _context;
        public BooksController(BookStoreContext context)
        {
            _context = context;
        }
        public IActionResult GetAll()
        {
            return Ok(_context.Books);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.ID == id);
            if (book == null)
            {
                return NotFound("Book Not Found");
            }
            return Ok();
        }
        [HttpPost]
        public IActionResult Create(Book book)
        {
            book.ID = _context.Books.Max(b => b.ID) + 1;
            _context.Books.Add(book);
            return Ok();
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Book updateBook)
        {
            var book = _context.Books.FirstOrDefault(b => b.ID == id);
            if (book == null)
            {
                return NotFound("Book Not Found");
            }
            book.Title = updateBook.Title;
            book.Author = updateBook.Author;
            book.Price = updateBook.Price;

            _context.Books.Add(book);
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.ID ==id);
            if (book == null)
            {
                return NotFound("Book Not Found");
            }
            _context.Books.Remove(book);
            return Ok();
        }
    }
}
