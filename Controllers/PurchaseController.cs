using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Models;
using System.Linq;

namespace InventoryManagement.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly AppDbContext _context;

        public PurchaseController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            ViewBag.Products = _context.Products.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(PurchaseOrder order)
        {
            _context.PurchaseOrders.Add(order);

            var product = _context.Products.Find(order.ProductId);
            product.Stock += order.Quantity;

            _context.StockTransactions.Add(new StockTransaction
            {
                ProductId = order.ProductId,
                Quantity = order.Quantity,
                Type = "Purchase",
                Date = DateTime.Now
            });

            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}