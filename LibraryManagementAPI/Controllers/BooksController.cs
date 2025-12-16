using LibraryManagementAPI.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementAPI.Models;


namespace LibraryManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        private readonly Dictionary<string, int> _userBorrows = new();

        public BooksController(LibraryDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetBooks()
            => Ok(await _context.Books.Where(b => !b.IsCheckedOut).ToListAsync());

        [HttpPost("search")]
        public IActionResult Search([FromQuery] string title)
        {
            var book = _context.Books.FirstOrDefault(b =>
                b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
            return book != null && !book.IsCheckedOut
                ? Ok($"{book.Title} disponible")
                : NotFound("Livre non trouvé ou emprunté");
        }

        [HttpPost("borrow/{id}")]
        public IActionResult Borrow(int id, [FromQuery] string userId)
        {
            if (_userBorrows.GetValueOrDefault(userId, 0) >= 3)
                return BadRequest("Limite de 3 livres atteinte");

            var book = _context.Books.Find(id);
            if (book == null || book.IsCheckedOut) return BadRequest("Livre indisponible");

            book.IsCheckedOut = true;
            book.BorrowedBy = userId;
            _userBorrows[userId] = _userBorrows.GetValueOrDefault(userId, 0) + 1;
            _context.SaveChanges();
            return Ok("Livre emprunté");
        }

        [HttpPost("return/{id}")]
        public IActionResult Return(int id, [FromQuery] string userId)
        {
            var book = _context.Books.Find(id);
            if (book?.BorrowedBy != userId) return BadRequest("Non autorisé");

            book.IsCheckedOut = false;
            book.BorrowedBy = null;
            _userBorrows[userId]--;
            _context.SaveChanges();
            return Ok("Livre retourné");
        }
    }

}
