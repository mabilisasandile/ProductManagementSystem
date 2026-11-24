using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductManagementSystem.Application;

namespace ProductManagementSystem.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _service;

        public IndexModel(IProductService service)
        {
            _service = service;
        }

        public async Task<JsonResult>OnGetGetProducts()
        {
            var products = await _service.GetProducts();

            return new JsonResult(products);
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _service.Delete(id);

            return new JsonResult("Success");
        }
    }
}
