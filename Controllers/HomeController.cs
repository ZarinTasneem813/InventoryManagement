using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Models;
using System.Linq;

namespace InventoryManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.ToList();

            ViewBag.TotalProducts = products.Count;
            ViewBag.TotalStock = products.Sum(p => p.Stock);
            ViewBag.LowStock = products.Where(p => p.Stock < 5).Count();

            return View(products);
        }
    }
}