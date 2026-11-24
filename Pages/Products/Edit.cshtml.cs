using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductManagementSystem.Application;

namespace ProductManagementSystem.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly IProductService _service;

        [BindProperty(SupportsGet = true)]
        public int ProductId { get; set; }

        public EditModel(IProductService service)
        {
            _service = service;
        }

        [BindProperty]
        public ProductDto Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int productId)
        {
            ProductId = productId;
            Product = await _service.GetProduct(productId);

            if (Product == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync([FromBody] UpdateProductRequest request)
        {
            await _service.Update(request);

            return new JsonResult("Success");
        }
    }
}
