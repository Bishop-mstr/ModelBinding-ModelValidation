using System;
using System.ComponentModel.DataAnnotations;

namespace ProductsValidation.Models
{
    public class Product
    {
        public enum Category { Toy, Technique, Clothes, Transport }

        public int Id { get; set; }

        public Category Type { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [ProductDescription]
        public string Description { get; set; }

        [Range(0, 100000, ErrorMessage = "Price must be between 0 and 100000.")]
        public decimal Price { get; set; }
    }

    public class ProductDescriptionAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var description = value as string;
            if (string.IsNullOrEmpty(description))
            {
                return ValidationResult.Success;
            }

            if (description.Length <= 2)
            {
                return new ValidationResult("Description length must be longer than 2 symbols.");
            }

            var product = validationContext.ObjectInstance as Product;
            if (product != null && !string.IsNullOrEmpty(product.Name))
            {
                if (string.Equals(description, product.Name, StringComparison.Ordinal))
                {
                    return new ValidationResult("Description must not be equal to Name.");
                }

                if (!description.StartsWith(product.Name, StringComparison.Ordinal))
                {
                    return new ValidationResult("Description must start with the Name of the product.");
                }
            }

            return ValidationResult.Success;
        }
    }
}