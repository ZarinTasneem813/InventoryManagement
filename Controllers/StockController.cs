using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Models;
using System.Linq;

namespace InventoryManagement.Controllers
{
    public class StockController : Controller
    {
        private readonly AppDbContext _context;

        public StockController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var transactions = _context.StockTransactions.ToList();
            return View(transactions);
        }
    }
}