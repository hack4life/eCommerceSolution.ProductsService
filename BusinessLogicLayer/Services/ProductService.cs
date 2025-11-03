using AutoMapper;
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using System.Linq.Expressions;

namespace BusinessLogicLayer.Services
{
    public class ProductService(IProductsRepository productsRepository, IMapper mapper) : IProductService
    {
        public async Task<IEnumerable<ProductResponse>> GetAllProductsAsync()
        {
            var products = await productsRepository.GetProductsAsync();
            return mapper.Map<IEnumerable<ProductResponse>>(products);

        }

        public async Task<IEnumerable<ProductResponse?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> conditionExpression)
        {
            IEnumerable<Product?> products = await productsRepository.GetProductsByConditionAsync(conditionExpression);
            return mapper.Map<IEnumerable<ProductResponse?>>(products);
        }

        public async Task<ProductResponse?> GetProductByConditionAsync(Expression<Func<Product, bool>> conditionExpression)
        {
            Product? product = await productsRepository.GetProductByConditionAsync(conditionExpression);
            if (product == null)
            {
                return null;
            }
            return mapper.Map<ProductResponse>(product);
        }

        public async Task<ProductResponse?> AddProductAsync(ProductAddRequest productAddRequest)
        {
            var product = mapper.Map<Product>(productAddRequest);
            if (product == null)
            {
                return null;
            }

            var createdProduct = await productsRepository.AddProductAsync(product);
            if (createdProduct == null)
            {

                return null;
            }

            return mapper.Map<ProductResponse>(createdProduct);

        }

        public async Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest productUpdateRequest)
        {
            var product = mapper.Map<Product>(productUpdateRequest);
            if (product == null)
            {
                return null;
            }

            var updatedProduct = await productsRepository.UpdateProductAsync(product);
            if (updatedProduct == null)
            {

                return null;
            }

            return mapper.Map<ProductResponse>(updatedProduct);
        }

        public async Task<bool> DeleteProduct(Guid productID)
        {
            return await productsRepository.DeleteProduct(productID);
        }

    }
}
