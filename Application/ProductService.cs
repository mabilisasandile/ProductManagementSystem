using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application
{
    public class ProductService: IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductDto>> GetProducts()
        {
            var products = await _repository.GetAllAsync();

            return products.Select(Map).ToList();
        }

        public async Task<ProductDto?> GetProduct(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            return product == null ? null : Map(product);
        }

        public async Task Create(CreateProductRequest request)
        {
            var product = new Product(
                0,
                request.Name,
                request.Description,
                request.Price,
                request.Quantity);

            await _repository.AddAsync(product);
        }

        public async Task Update(UpdateProductRequest request)
        {
            var product = await _repository.GetByIdAsync(request.Id);

            if (product == null)
                return;

            product.Update(
                request.Name,
                request.Description,
                request.Price,
                request.Quantity);

            await _repository.UpdateAsync(product);
        }

        public async Task Delete(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return;

            await _repository.DeleteAsync(product);
        }

        private static ProductDto Map(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Quantity = product.Quantity,
            };
        }
    }
}
