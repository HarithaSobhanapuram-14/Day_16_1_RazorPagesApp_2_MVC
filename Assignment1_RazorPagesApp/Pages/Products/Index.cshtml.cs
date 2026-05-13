using Assignment1_RazorPagesApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment1_RazorPagesApp.Pages.Products
{
    public class IndexModel : PageModel
    {
        public static List<Product> Products = new List<Product>();

        [BindProperty]
        public Product Product { get; set; } = new Product();

        public void OnGet()
        {
            Product.Categories = new List<Category>
            {
                new Category(),
                new Category(),
                new Category()
            };
        }

        public IActionResult OnPost()
        {
            Product.ProductID = Products.Count + 1;

            Product.Categories = Product.Categories
                .Where(c => !string.IsNullOrWhiteSpace(c.CategoryName))
                .ToList();

            Products.Add(Product);

            return RedirectToPage();
        }
    }
}