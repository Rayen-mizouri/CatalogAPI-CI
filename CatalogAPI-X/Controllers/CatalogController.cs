using CatalogAPI_X.Models;
using Microsoft.AspNetCore.Mvc;

namespace CatalogAPI_X.Controllers
{
    public class CatalogController : Controller
    {
        private static readonly List<Product> _products = new();
        private static int _nextId = 1;
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost("create-product")]
        public IActionResult CreateProduct(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return Ok(product);
        }
        [HttpGet("get-all")]
        public IActionResult GetAllProducts()
        {
            return Ok(_products);
        }
        [HttpGet("get-by-id/{id}")]
        public IActionResult GetProductById(int id)
        {
            var prod = _products.FirstOrDefault(p => p.Id == id);
            if (prod == null)
                return NotFound();
            return Ok(prod);
        }
    }
}

