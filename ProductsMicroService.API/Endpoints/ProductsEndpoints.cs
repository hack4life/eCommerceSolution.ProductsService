using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using Microsoft.AspNetCore.Http.HttpResults;
using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;

namespace ProductsMicroService.API.Endpoints
{
    public static class ProductsEndpoints
    {
        public static void MapProductsEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/products").WithTags("Products").AddFluentValidationAutoValidation();

            group.MapGet("/", async (IProductService productService) =>
            {
                var products = await productService.GetAllProductsAsync();
                return Results.Ok(products);

            })
            .WithName("GetAllProducts")
            .Produces<IEnumerable<ProductResponse>>(StatusCodes.Status200OK);

            group.MapGet("/search/product-id/{productId}", async (string productId, IProductService productService) =>
            {
                if (string.IsNullOrEmpty(productId))
                {
                    return Results.BadRequest("Invalid product Id");
                }
                Guid productIdGuid = Guid.Parse(productId);
                var product = await productService.GetProductByConditionAsync(p => p.ProductID == productIdGuid);
                if (product == null)
                {
                    return Results.NotFound("Product not found.");
                }
                return Results.Ok(product);
            })
            .WithName("GetProductById")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces<BadRequest>();
            ;

            group.MapGet("/products/search/{searchString}", async (string searchString, IProductService productService) =>
            {
                if (string.IsNullOrEmpty(searchString))
                {
                    return Results.BadRequest("Invalid request");
                }
                var products = await productService.GetProductsByConditionAsync(p =>
                   (p.ProductName!.ToLower().Contains(searchString) ||
                    (p.Category!.ToLower().Contains(searchString))));

                if (products == null)
                {
                    return Results.NotFound("No products found.");
                }

                return Results.Ok(products);
            }
            )
            .WithName("SearchProduct")
            .Produces<IEnumerable<ProductResponse>>(StatusCodes.Status200OK)
            .Produces<BadRequest>();

            group.MapPost("/", async (ProductAddRequest productAddRequest, IProductService productService) =>
            {
                if (productAddRequest == null)
                {
                    return Results.BadRequest("Invalid request");
                }
                var product = await productService.AddProductAsync(productAddRequest);
                if (product == null)
                {
                    return Results.InternalServerError("An error has occurred while adding product.");
                }
                return Results.Ok(product);
            })
             .WithName("AddProduct")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces<BadRequest>();

            group.MapPut("/", async (ProductUpdateRequest productUpdateRequest, IProductService productService) =>
            {
                if (productUpdateRequest == null)
                {
                    return Results.BadRequest("Invalid request");
                }
                var product = await productService.UpdateProductAsync(productUpdateRequest);
                if (product == null)
                {

                    return Results.InternalServerError("An error has occured while updating product.");
                }
                return Results.Ok(product);
            })
            .WithName("UpdateProduct")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces<BadRequest>();
            ;

            group.MapDelete("/{productId}", async (string productId, IProductService productService) =>
            {
                if (string.IsNullOrEmpty(productId))
                {
                    return Results.BadRequest("Invalid request");
                }
                Guid productIdGuid = Guid.Parse(productId);
                var isDeleted = await productService.DeleteProduct(productIdGuid);

                return Results.Ok($"Product {productId} is deleted successful");
            })
            .WithName("DeleteProduct")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces<BadRequest>();
            ;
        }
    }
}
