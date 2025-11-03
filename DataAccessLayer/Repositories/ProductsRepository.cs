using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace DataAccessLayer.Repositories
{
    public class ProductsRepository(ApplicationDbContext dbContext, ILogger<ProductsRepository> logger) : IProductsRepository
    {
        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            return await dbContext.Products.ToListAsync();

        }

        public async Task<Product?> GetProductByConditionAsync(Expression<Func<Product, bool>> condition)
        {
            return await dbContext.Products.FirstOrDefaultAsync(condition);

        }

        public async Task<Product?> AddProductAsync(Product product)
        {
            product.ProductID = Guid.NewGuid();
            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> UpdateProductAsync(Product product)
        {
            var existingProduct = await dbContext.Products.FirstOrDefaultAsync(temp => temp.ProductID == product.ProductID);
            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.ProductName = product.ProductName;
            existingProduct.UnitPrice = product.UnitPrice;
            existingProduct.QuantityInStock = product.QuantityInStock;
            existingProduct.Category = product.Category;

            await dbContext.SaveChangesAsync();

            return existingProduct;
        }

        public async Task<bool> DeleteProduct(Guid productId)
        {
            var existingProduct = await dbContext.Products.FirstOrDefaultAsync(p => p.ProductID == productId);
            if (existingProduct == null)
            {
                return false;
            }

            dbContext.Products.Remove(existingProduct);
            int affectedRowsCount = await dbContext.SaveChangesAsync();
            return (affectedRowsCount > 0);
        }

        public async Task<IEnumerable<Product?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> condition)
        {
            return await dbContext.Products.Where(condition).ToListAsync();
        }
    }
}
