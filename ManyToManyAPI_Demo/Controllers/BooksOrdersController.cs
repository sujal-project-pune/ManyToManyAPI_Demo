using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ManyToManyAPI_Demo.Data;
using ManyToManyAPI_Demo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ManyToManyAPI_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksOrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksOrdersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/BooksOrders/GetAllBooks
        [HttpGet("GetAllBooks")]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {
            return await _context.Books.ToListAsync();
        }

        // GET: api/BooksOrders/GetAllOrders
        [HttpGet("GetAllOrders")]
        public async Task<ActionResult<IEnumerable<Order>>> GetAllOrders()
        {
            return await _context.Orders
                .Include(o => o.Books)
                .ThenInclude(bo => bo.Book)
                .ToListAsync();
        }

        // POST: api/BooksOrders/AddBook
        [HttpPost("AddBook")]
        public async Task<ActionResult<Book>> AddBook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAllBooks), new { id = book.BookId }, book);
        }

        // POST: api/BooksOrders/AddOrder
        [HttpPost("AddOrder")]
        public async Task<ActionResult<Order>> AddOrder(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAllOrders), new { id = order.OrderId }, order);
        }

        // POST: api/BooksOrders/AddBookToOrder
        [HttpPost("AddBookToOrder")]
        public async Task<IActionResult> AddBookToOrder(int bookId, int orderId, int quantity)
        {
            var bookOrder = new BookOrder
            {
                BookId = bookId,
                OrderId = orderId,
                Quantity = quantity
            };

            _context.BookOrders.Add(bookOrder);
            await _context.SaveChangesAsync();

            return Ok("Book added to order successfully!");
        }
    }
}
