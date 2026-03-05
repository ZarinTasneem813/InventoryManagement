using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Models;
using System.Linq;

namespace InventoryManagement.Controllers
{
    public class SalesController : Controller
    {
        private readonly AppDbContext _context;

        public SalesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            ViewBag.Products = _context.Products.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(SalesOrder order)
        {
            var product = _context.Products.Find(order.ProductId);

            if (product.Stock < order.Quantity)
            {
                return Content("Not enough stock");
            }

            product.Stock -= order.Quantity;

            _context.SalesOrders.Add(order);

            _context.StockTransactions.Add(new StockTransaction
            {
                ProductId = order.ProductId,
                Quantity = order.Quantity,
                Type = "Sale",
                Date = DateTime.Now
            });

            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}