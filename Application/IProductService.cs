namespace ProductManagementSystem.Application
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetProducts();
        Task<ProductDto?> GetProduct(int  id);
        Task Create(CreateProductRequest request);
        Task Update(UpdateProductRequest request);
        Task Delete(int id);
    }
}
