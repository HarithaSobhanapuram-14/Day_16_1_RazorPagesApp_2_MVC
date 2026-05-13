using Assignment1_RazorPagesApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment1_RazorPagesApp.Pages.Products
{
    public class DetailsModel : PageModel
    {
        public Product? Product { get; set; }

        public void OnGet(int id)
        {
            Product = IndexModel.Products
                .FirstOrDefault(p => p.ProductID == id);
        }
    }
}