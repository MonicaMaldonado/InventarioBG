using Inventario.Models;

namespace Inventario.Repository
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<int> CreateProductAsync(Product product); // Devuelve el Id del nuevo producto
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int id);

        
        Task<int> CreateProductStockAsync(ProductStock stock);
        Task<bool> UpdateProductStockAsync(ProductStock stock);
        Task<bool> DeleteProductStockAsync(int id);
    }
}
