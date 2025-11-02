using DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace DataAccessLayer.Repositories
{
    public interface IProductsRepository
    {
        Task<Product?> AddProductAsync(Product product);
        Task<bool> DeleteProduct(Guid productId);
        Task<Product?> GetProductByConditionAsync(Expression<Func<Product, bool>> condition);
        Task<IEnumerable<Product?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> condition);
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<Product?> UpdateProductAsync(Product product);
    }
}