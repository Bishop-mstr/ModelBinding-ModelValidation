using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ProductsValidation.Models;
using ProductsValidation.Services;

namespace ProductsValidation.Controllers
{
    public class ProductsController : Controller
    {
        private readonly List<Product> myProducts;

        public ProductsController(Data data)
        {
            myProducts = data.Products;
        }

        public IActionResult Index(int filterId, string filtername)
        {
            return View(myProducts);
        }

        public IActionResult View(int id)
        {
            Product prod = myProducts.Find(p => p.Id == id);
            if (prod != null)
            {
                return View(prod);
            }

            return View("NotExists");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Product prod = myProducts.Find(p => p.Id == id);
            if (prod != null)
            {
                return View(prod);
            }

            return View("NotExists");
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            int index = myProducts.FindIndex(p => p.Id == product.Id);
            if (index == -1)
            {
                return View("NotExists");
            }

            myProducts[index] = product;
            return View("View", product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            int nextId = myProducts.Any() ? myProducts.Max(p => p.Id) + 1 : 1;
            return View(new Product { Id = nextId });
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            if (product.Id <= 0 || myProducts.Any(p => p.Id == product.Id))
            {
                product.Id = myProducts.Any() ? myProducts.Max(p => p.Id) + 1 : 1;
            }

            myProducts.Add(product);
            return View("View", product);
        }

        public IActionResult Delete(int id)
        {
            Product prod = myProducts.Find(p => p.Id == id);
            if (prod == null)
            {
                return View("NotExists");
            }

            myProducts.Remove(prod);
            return View("Index", myProducts);
        }

        [HttpGet]
        public IActionResult EditPrices(Product.Category category)
        {
            var model = new EditCategoryPricesViewModel
            {
                Category = category,
                Products = myProducts
                    .Where(p => p.Type == category)
                    .Select(p => new ProductPriceItem
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price
                    })
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult EditPrices(EditCategoryPricesViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            foreach (var item in model.Products)
            {
                var existing = myProducts.Find(p => p.Id == item.Id);
                if (existing != null)
                {
                    existing.Price = item.Price;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}