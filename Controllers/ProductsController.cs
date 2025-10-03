using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AzureTableMvc.Models;
using AzureTableMvc.Services;

namespace AzureTableMvc.Controllers
{
    public class ProductsController : Controller
    {
        private readonly TableStorageService _service;

        public ProductsController(TableStorageService service)
        {
            _service = service;
        }

        // GET /Products
        public async Task<IActionResult> Index()
        {
            var items = await _service.GetAllProductsAsync();
            return View(items);
        }

        // GET /Products/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Product());
        }

        // POST /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model)
        {
            if (!ModelState.IsValid) return View(model);

            // Ensure keys
            model.PartitionKey = string.IsNullOrWhiteSpace(model.PartitionKey) ? "products" : model.PartitionKey;
            model.RowKey = string.IsNullOrWhiteSpace(model.RowKey) ? Guid.NewGuid().ToString() : model.RowKey;

            await _service.UpsertProductAsync(model);
            return RedirectToAction(nameof(Index));
        }
    }
}
