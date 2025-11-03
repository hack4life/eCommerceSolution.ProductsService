using BusinessLogicLayer.DTO;
using DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace BusinessLogicLayer.ServiceContracts
{
    public interface IProductService
    {
        Task<ProductResponse?> AddProductAsync(ProductAddRequest productAddRequest);
        Task<bool> DeleteProduct(Guid productID);
        Task<IEnumerable<ProductResponse>> GetAllProductsAsync();
        Task<ProductResponse?> GetProductByConditionAsync(Expression<Func<Product, bool>> conditionExpression);
        Task<IEnumerable<ProductResponse?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> conditionExpression);
        Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest productUpdateRequest);
    }
}