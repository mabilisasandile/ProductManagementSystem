using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductManagementSystem.Application;

namespace ProductManagementSystem.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly IProductService _service;

        public CreateModel(IProductService service)
        {
            _service = service;
        }

        public async Task<IActionResult>OnPostAsync([FromBody] CreateProductRequest request)
        {
            await _service.Create(request);
            return new JsonResult("Success");
        }
    }
}
