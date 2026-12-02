using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductsValidation.Models
{
    public class EditCategoryPricesViewModel
    {
        public Product.Category Category { get; set; }
        public List<ProductPriceItem> Products { get; set; } = new List<ProductPriceItem>();
    }

    public class ProductPriceItem
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Range(0, 100000, ErrorMessage = "Price must be between 0 and 100000.")]
        public decimal Price { get; set; }
    }
}