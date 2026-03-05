using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Models;
using System.Linq;

namespace InventoryManagement.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // LIST PRODUCTS
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        // CREATE PAGE
        public IActionResult Create()
        {
            return View();
        }

        // SAVE PRODUCT
        [HttpPost]
        public IActionResult Create(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDIT PAGE
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            return View(product);
        }

        // UPDATE PRODUCT
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE PAGE
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            return View(product);
        }

        // DELETE CONFIRM
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DETAILS CONFIRM
        public IActionResult Details(int id)
        {
            var product = _context.Products.Find(id);
            return View(product);
        }

    }
}